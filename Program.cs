//START Conversion Control Center BACKEND
/*
Installations Needed:
    ASP.NET Framework within Visual Studio
    NuGet Package: Microsoft.Data.SqlClient
*/

using Microsoft.Data.SqlClient; //for connecting to ConversionDB
using System.Data; //for reading query results
using System.Diagnostics; //for executing CED.DataConversion, launching application in default browser automatically


namespace ConversionControlCenter;

record SetEnabledRequest(bool Enabled); //allows for checkboxes to update, frontend JSON is converted so that backend can understand it
record SetActionRequest(string? Action); //allows for Action in Config table to be changed, frontend JSON is converted so that backend can understand it

record ConfigRow( //used for Config table
    string StepName,
    int StepOrder,
    bool Enabled,
    string Action,
    string? PossibleActions
);

record ConversionJobSummaryRow( //used for Conversion Job Summary table AND for Job History (10 Most Recent Runs) table
    Guid ConversionJobId,
    string Status,
    TimeSpan Duration,
    DateTime StartDateTime,
    DateTime? EndDateTime,
    string? ExecutedBy,
    int ExceptionErrorCount,
    int ValidationErrorCount
);

record ConversionJobStepRow( //used for Conversion Job Steps table
    string StepName,
    long StepNumber,
    string? DocumentName,
    string Status,
    TimeSpan? Duration,
    DateTime? StartDateTime,
    DateTime? EndDateTime,
    int? SourceRecordCount,
    int? DocumentRecordCount,
    int? WorkflowRecordCount,
    int? FinalRecordCount,
    int? ExceptionErrorCount,
    int? ValidationErrorCount
);

record ValidationLogRow( //used for Validation Log table
    long ValidationLogId,
    string DocumentName,
    string DocumentBusinessKey,
    string PropertyListName,
    string PropertyName,
    string PropertyValue,
    string Message,
    string ErrorCode,
    string ErrorSeverity,
    DateTime LogDate
);

record SystemExceptionLogRow( //used for System Exception Log table
    long SystemExceptionLogId,
    string DocumentName,
    string DocumentBusinessKey,
    string PropertyListName,
    string PropertyName,
    string PropertyValue,
    string Message,
    string Source,
    string Type,
    string? StackTrace,
    DateTime LogDate
);

public class Program
{
    //============================================================================
    //GLOBALS + HELPER FUNCTIONS:
    //============================================================================
    private static readonly object _toggleLock = new(); //used for queueing PUT/POST requests

    private static readonly object _runLock = new(); //for preventing double Runs
    private static bool _isRunInProgress = false; //run status information
    private static Guid? _currentRunJobId = null; //current job code

    //extra run information
    private static int? _lastExitCode = null;
    private static DateTime? _lastRunStarted = null;
    private static DateTime? _lastRunEnded = null;
    private static string? _lastStdOut = null;
    private static string? _lastStdErr = null;

    //helper function to get the path of the data conversion exe
    private static string GetDataConversionExePath() //To Do: configure
    {
        #if DEBUG
                return @"C:\C3\MAL\DataConversion\Debug\net8.0\CED.DataConversion.exe";
        #elif RELEASE
                return @"C:\C3\MAL\DataConversion\Release\net8.0\CED.DataConversion.exe";
        #endif
    }

    //helper function to get the most recent job ID from the DB
    private static Guid GetLatestConversionJobId(string connStr)
    {
        //connect to DB
        using var conn = new SqlConnection(connStr);
        conn.Open();

        //find most recent job ID and return it
        using var cmd = new SqlCommand(@"SELECT TOP (1) [ConversionJobId]
                                         FROM [Log].[ConversionJob]
                                         ORDER BY [StartDateTime] DESC;
                                        ", conn);

        var result = cmd.ExecuteScalar(); //store result

        if (result == null || result == DBNull.Value)
            throw new InvalidOperationException("No ConversionJobId found in [Log].[ConversionJob]."); //error check

        return (Guid)result; //return result to global variable
    }

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args); //ASP.NET Core app builder
        var app = builder.Build(); //building the app

        var connStr = builder.Configuration.GetConnectionString("ConversionDB") ?? throw new InvalidOperationException("Missing connection string for 'ConversionDB'"); //getting connection string for DB connection

        app.UseDefaultFiles(); //using index.html
        app.UseStaticFiles(); //use wwwroot folder


        //============================================================================
        //TITLE + NAV BAR:
        //============================================================================
        //GET endpoint to test SQL connection, also used to fetch the DB name and display it on the site
        app.MapGet("/api/sql/test", () =>
        {
            var connStr = builder.Configuration.GetConnectionString("ConversionDB");

            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //get DB name
            using var cmd = new SqlCommand("SELECT DB_NAME()", conn);
            var dbName = cmd.ExecuteScalar()?.ToString();

            return Results.Ok(new
            {
                //return connection status and DB name to user
                connected = true,
                database = dbName
            });
        });


        //============================================================================
        //CONFIG TAB:
        //============================================================================
        //PUT endpoint for bulk enable/disable checkboxes
        app.MapPut("/api/config/steps/toggleAll", (SetEnabledRequest body) =>
        {
            lock (_toggleLock)
            {
                //connect to DB
                using var conn = new SqlConnection(connStr);
                conn.Open();

                //update all steps and return results
                using var cmd = new SqlCommand(@"UPDATE [Log].[ConversionStep]
                                                 SET [Enabled] = @Enabled;
                                                ", conn);

                cmd.Parameters.Add(new SqlParameter("@Enabled", SqlDbType.Bit) { Value = body.Enabled });

                var affected = cmd.ExecuteNonQuery();
                return Results.Ok(new { enabled = body.Enabled, updatedRows = affected });
            }
        });

        //POST endpoint to start the conversion process once the user clicks "Run"
        app.MapPost("/api/run/start", () =>
        {
            lock (_runLock) //prevent collisions
            {
                if (_isRunInProgress)
                    return Results.Conflict(new { running = true, message = "Run already in progress." }); //error check

                _isRunInProgress = true;
                _lastExitCode = null;
                _lastRunStarted = DateTime.Now;
                _lastRunEnded = null;
                _lastStdOut = null;
                _lastStdErr = null;
                _currentRunJobId = null;
            }

            var exePath = GetDataConversionExePath(); //path to conversion exe file
            if (!System.IO.File.Exists(exePath))
            {
                lock (_runLock) { _isRunInProgress = false; }
                return Results.Problem($"CED.DataConversion.exe not found at: {exePath}"); //error check
            }

            Guid beforeJobId = Guid.Empty; //getting jobID before a run
            try
            {
                beforeJobId = GetLatestConversionJobId(connStr);
            }
            catch
            {
            }

            try //running the process
            {
                var psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    WorkingDirectory = Path.GetDirectoryName(exePath)!,
                    UseShellExecute = false, //launching the exe directly
                    CreateNoWindow = false, //allowing the exe to show output in the console window already made by the site
                    RedirectStandardOutput = false, //writing output directly to the console
                    RedirectStandardError = false, //writing error output directly to the console
                };

                var p = new Process { StartInfo = psi };
                p.Start();

                _ = Task.Run(async () =>
                {
                    try
                    {
                        //var stdoutTask = p.StandardOutput.ReadToEndAsync();
                        //var stderrTask = p.StandardError.ReadToEndAsync();

                        while (!p.HasExited) //getting most recent job ID during running process
                        {
                            try
                            {
                                var latest = GetLatestConversionJobId(connStr);
                                if (latest != beforeJobId)
                                {
                                    lock (_runLock) { _currentRunJobId = latest; }
                                    break;
                                }
                            }
                            catch
                            {
                            }

                            await Task.Delay(500);
                        }

                        await p.WaitForExitAsync(); //exe finished, Run is complete

                        //update Run variables
                        //var stdout = await stdoutTask;
                        //var stderr = await stderrTask;
                        lock (_runLock)
                        {
                            _lastExitCode = p.ExitCode;
                            _lastRunEnded = DateTime.Now;
                            _isRunInProgress = false;
                            //_lastStdOut = stdout;
                            //_lastStdErr = stderr;
                            _lastStdOut = null;
                            _lastStdErr = null;

                            if (_currentRunJobId == null)
                            {
                                try { _currentRunJobId = GetLatestConversionJobId(connStr); }
                                catch { }
                            }
                        }
                    }
                    catch (Exception ex) //error check
                    {
                        lock (_runLock)
                        {
                            _lastExitCode = -1;
                            _lastRunEnded = DateTime.Now;
                            _isRunInProgress = false;
                            _lastStdErr = (_lastStdErr ?? "") + "\n[C3 runner error] " + ex;
                        }
                    }
                    finally
                    {
                        p.Dispose();
                    }
                });

                DateTime? startedAt;
                lock (_runLock) { startedAt = _lastRunStarted; }

                return Results.Ok(new { started = true, startedAt });
            }
            catch (Exception ex) //error check
            {
                lock (_runLock) { _isRunInProgress = false; }
                return Results.Problem("Failed to start process: " + ex.Message);
            }
        });

        //GET endpoint to check status of the Run button
        app.MapGet("/api/run/status", () =>
        {
            lock (_runLock) //prevent collisions
            {
                return Results.Ok(new
                {
                    running = _isRunInProgress,
                    lastExitCode = _lastExitCode,
                    lastRunStarted = _lastRunStarted,
                    lastRunEnded = _lastRunEnded,
                    lastStdOut = _lastStdOut,
                    lastStdErr = _lastStdErr,
                    currentRunJobId = _currentRunJobId
                });
            }
        });

        //GET endpoint for Config Table in Config Tab
        app.MapGet("/api/steps", () =>
        {
            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //find steps and return them
            using var cmd = new SqlCommand(@"SELECT [StepName] 
                                             ,[StepOrder] 
                                             ,[Enabled]
                                             ,[Action]
                                             ,[PossibleActions]
                                             FROM [Log].[ConversionStep]
                                             ORDER BY [StepOrder] ASC;
                                            ", conn);

            using var r = cmd.ExecuteReader();

            var rows = new List<ConfigRow>();
            while (r.Read())
            {
                rows.Add(new ConfigRow(
                    StepName: r.GetString(0),
                    StepOrder: r.GetInt16(1),
                    Enabled: r.GetBoolean(2),
                    Action: r.GetString(3),
                    PossibleActions: r.IsDBNull(4) ? null : r.GetString(4)
                ));
            }

            return Results.Ok(new { count = rows.Count, steps = rows });
        });

        //PUT endpoint for switching "enabled" flag on and off for one step in DB
        app.MapPut("/api/steps/{stepName}/checkbox", (string stepName, SetEnabledRequest body) =>
        {
            lock (_toggleLock) //preventing collisions
            {
                //connect to DB
                using var conn = new SqlConnection(connStr);
                conn.Open();

                //update current step checkbox and return results
                using var cmd = new SqlCommand(@"UPDATE [Log].[ConversionStep]
                                                 SET [Enabled] = @Enabled
                                                 WHERE [StepName] = @StepName;
                                                ", conn);

                cmd.Parameters.Add(new SqlParameter("@Enabled", SqlDbType.Bit) { Value = body.Enabled });
                cmd.Parameters.Add(new SqlParameter("@StepName", SqlDbType.NVarChar, 255) { Value = stepName });

                var affected = cmd.ExecuteNonQuery();

                if (affected == 0)
                    return Results.NotFound($"No row found in [Log].[ConversionStep] with StepName='{stepName}'."); //error check

                return Results.Ok(new { stepName, enabled = body.Enabled });
            }
        });

        //PUT endpoint for updating Action for one step in DB
        app.MapPut("/api/steps/{stepName}/action", (string stepName, SetActionRequest body) =>
        {
            lock (_toggleLock)
            {
                //connect to DB
                using var conn = new SqlConnection(connStr);
                conn.Open();

                //update current step Action and return results
                using var cmd = new SqlCommand(@"UPDATE [Log].[ConversionStep]
                                                 SET [Action] = @Action
                                                 WHERE [StepName] = @StepName;
                                                ", conn);

                cmd.Parameters.Add(new SqlParameter("@StepName", SqlDbType.NVarChar, 255) { Value = stepName });

                if (string.IsNullOrWhiteSpace(body.Action))
                    cmd.Parameters.Add(new SqlParameter("@Action", SqlDbType.NVarChar, 255) { Value = DBNull.Value });
                else
                    cmd.Parameters.Add(new SqlParameter("@Action", SqlDbType.NVarChar, 255) { Value = body.Action });

                var affected = cmd.ExecuteNonQuery();

                if (affected == 0)
                    return Results.NotFound($"No row found in [Log].[ConversionStep] with StepName='{stepName}'."); //error check

                return Results.Ok(new { stepName, action = body.Action });
            }
        });


        //============================================================================
        //CONVERSION JOB SUMMARY TAB:
        //============================================================================
        //GET endpoint for Conversion Job Summary table
        app.MapGet("/api/job/summary", (Guid? jobId) =>
        {
            Guid resolvedJobId;

            if (jobId.HasValue) //if a job id was specified this is a historical view
            {
                resolvedJobId = jobId.Value; //historical view
            }
            else //it is the most recent job id
            {
                lock (_runLock) //use job ID of latest job
                {
                    resolvedJobId = _currentRunJobId ?? GetLatestConversionJobId(connStr);
                }
            }

            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for the Conversion Job Summary table
            using var cmd = new SqlCommand(@"SELECT TOP (1) [ConversionJobId]
                                             ,[Status]
                                             ,CONVERT(TIME, ISNULL([EndDateTime], GETDATE()) - [StartDateTime]) AS [Duration]
                                             ,[StartDateTime]
                                             ,[EndDateTime]
                                             ,[ExecutedBy]
                                             ,[ExceptionErrorCount]
                                             ,[ValidationErrorCount]
                                             FROM [Log].[ConversionJob]
                                             WHERE [ConversionJobId] = @JobId
                                             ORDER BY [StartDateTime] DESC;
                                            ", conn);

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = resolvedJobId }); //add jobId for SQL filter

            using var r = cmd.ExecuteReader(); //read the row returned
            if (!r.Read())
                return Results.NotFound("No ConversionJob found for that JobId."); //error check

            //return JSON
            var row = new ConversionJobSummaryRow(
                r.GetGuid(0), //ConversionJobId
                r.GetString(1), //Status
                r.GetTimeSpan(2), //Duration
                r.GetDateTime(3), //StartDateTime
                r.IsDBNull(4) ? null : r.GetDateTime(4), //EndDateTime
                r.IsDBNull(5) ? null : r.GetString(5), //ExecutedBy
                r.IsDBNull(6) ? 0 : r.GetInt16(6), //ExceptionErrorCount
                r.IsDBNull(7) ? 0 : r.GetInt16(7) //ValidationErrorCount
            );

            return Results.Ok(row);
        });

        //POST endpoint to reset latest job's status if stuck Running
        app.MapPost("/api/job/reset-latest", () =>
        {
            lock (_runLock)
            {
                if (_isRunInProgress) //preventing a reset while a job is currently running
                    return Results.Conflict(new { message = "Cannot reset job while a run is currently in progress." });
            }

            //use job ID of latest job
            Guid jobId;
            lock (_runLock)
            {
                jobId = _currentRunJobId ?? GetLatestConversionJobId(connStr);
            }

            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for the Reset Job button
            using var cmd = new SqlCommand(@"UPDATE [Log].[ConversionJob]
                                             SET [Status] = 'Failed - Unhandled Exception'
                                             ,[EndDateTime] = GETDATE()
                                             WHERE [ConversionJobId] = @JobId
                                             AND [Status] = 'Running';

                                             UPDATE [Log].[ConversionJobStep]
                                             SET [Status] = 'Failed - Unhandled Exception'
                                             ,[EndDateTime] = GETDATE()
                                             WHERE [ConversionJobId] = @JobId
                                             AND [Status] = 'Running';
                                            ", conn);

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

            try
            {
                var affected = cmd.ExecuteNonQuery(); //affected job

                return Results.Ok(new
                {
                    success = true,
                    conversionJobId = jobId,
                    affectedRows = affected

                });
            }
            catch (Exception ex)
            {
                return Results.Problem("Failed to reset latest job: " + ex.Message); //error check
            }
        });

        //GET endpoint for Conversion Job Steps table
        app.MapGet("/api/job/steps", (Guid? jobId) =>
        {
            Guid resolvedJobId;

            if (jobId.HasValue) //if a job id was specified this is a historical view
            {
                resolvedJobId = jobId.Value; //historical view
            }
            else //it is the most recent job id
            {
                lock (_runLock) //use job ID of latest job
                {
                    resolvedJobId = _currentRunJobId ?? GetLatestConversionJobId(connStr);
                }
            }

            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for the Conversion Job Steps table including Pending status functionality
            using var cmd = new SqlCommand(@"SELECT cs.[StepName]
                                             ,[StepNumber] = ROW_NUMBER() OVER (ORDER BY cs.[StepOrder])
                                             ,[DocumentName] = cs.[RootDocument]
                                             ,[Status] = ISNULL(cjs.[Status], 'Pending')
                                             ,[Duration] = CASE WHEN cjs.[StartDateTime] IS NULL THEN NULL ELSE CONVERT(TIME, ISNULL(cjs.[EndDateTime], GETDATE()) - cjs.[StartDateTime]) END
                                             ,cjs.[StartDateTime]
                                             ,cjs.[EndDateTime]
                                             ,cjs.[SourceRecordCount]
                                             ,cjs.[DocumentRecordCount]
                                             ,cjs.[WorkflowRecordCount]
                                             ,cjs.[FinalRecordCount]
                                             ,cjs.[ExceptionErrorCount]
                                             ,cjs.[ValidationErrorCount]
                                             FROM [Log].[ConversionStep] cs WITH (NOLOCK)
                                             LEFT OUTER JOIN [Log].[ConversionJobStep] cjs WITH (NOLOCK)
                                             ON cs.[StepName] = cjs.[StepName]
                                             AND cjs.[ConversionJobId] = @JobId
                                             WHERE cs.[Enabled] = 1
                                             ORDER BY cs.[StepOrder] ASC;
                                            ", conn);

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = resolvedJobId }); //add jobId for SQL filter

            using var r = cmd.ExecuteReader(); //read the row returned

            var rows = new List<ConversionJobStepRow>(); //put each row into a list

            while (r.Read()) //go through all rows
            {
                //return JSON
                rows.Add(new ConversionJobStepRow(
                    StepName: r.GetString(0),
                    StepNumber: r.GetInt64(1),
                    DocumentName: r.IsDBNull(2) ? null : r.GetString(2),
                    Status: r.GetString(3),
                    Duration: r.IsDBNull(4) ? null : r.GetTimeSpan(4),
                    StartDateTime: r.IsDBNull(5) ? null : r.GetDateTime(5),
                    EndDateTime: r.IsDBNull(6) ? null : r.GetDateTime(6),
                    SourceRecordCount: r.IsDBNull(7) ? null : r.GetInt32(7),
                    DocumentRecordCount: r.IsDBNull(8) ? null : r.GetInt32(8),
                    WorkflowRecordCount: r.IsDBNull(9) ? null : r.GetInt32(9),
                    FinalRecordCount: r.IsDBNull(10) ? null : r.GetInt32(10),
                    ExceptionErrorCount: r.IsDBNull(11) ? null : Convert.ToInt16(r.GetValue(11)),
                    ValidationErrorCount: r.IsDBNull(12) ? null : Convert.ToInt16(r.GetValue(12))
                ));
            }

            return Results.Ok(new { jobId = resolvedJobId, count = rows.Count, steps = rows });
        });

        //GET endpoint for Validation Log Table
        app.MapGet("/api/job/validation", (Guid? jobId) =>
        {
            Guid resolvedJobId;

            if (jobId.HasValue) //if a job id was specified this is a historical view
            {
                resolvedJobId = jobId.Value; //historical view
            }
            else //it is the most recent job id
            {
                //TEMPORARY hardcoded sample job ID for testing
                resolvedJobId = Guid.Parse("0029AD63-6B71-4BA0-B5BC-65028C4D9786"); //temp normal code
                //resolvedJobId = Guid.Parse("2C71D1A8-176B-4109-90A1-D1DBE239E1D2"); //temp code for stress testing


                //lock (_runLock) //use job ID of latest job
                //{
                //    resolvedJobId = _currentRunJobId ?? GetLatestConversionJobId(connStr);
                //}
            }

            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for the Validation Log table
            using var cmd = new SqlCommand(@"SELECT [ValidationLogId]
                                             ,[DocumentName]
                                             ,[DocumentBusinessKey]
                                             ,[PropertyListName]
                                             ,[PropertyName]
                                             ,[PropertyValue]
                                             ,[Message]
                                             ,[ErrorCode]
                                             ,[ErrorSeverity]
                                             ,[LogDate]
                                             FROM [Log].[ValidationLog]
                                             WHERE [ConversionJobId] = @JobId
                                             ORDER BY [ValidationLogId];
                                            ", conn);

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = resolvedJobId }); //add jobId for SQL filter

            using var r = cmd.ExecuteReader(); //read the row returned

            var rows = new List<ValidationLogRow>(); //put each row into a list
            while (r.Read()) //go through all rows
            {
                //return JSON
                rows.Add(new ValidationLogRow(
                    ValidationLogId: r.GetInt64(0),
                    DocumentName: r.GetString(1),
                    DocumentBusinessKey: r.GetString(2),
                    PropertyListName: r.GetString(3),
                    PropertyName: r.GetString(4),
                    PropertyValue: r.GetString(5),
                    Message: r.GetString(6),
                    ErrorCode: r.GetString(7),
                    ErrorSeverity: r.GetString(8),
                    LogDate: r.GetDateTime(9)
                ));
            }

            return Results.Ok(new { jobId = resolvedJobId, count = rows.Count, logs = rows });
        });

        //GET endpoint for System Exception Log Table
        app.MapGet("/api/job/system-exception", (Guid? jobId) =>
        {
            Guid resolvedJobId;

            if (jobId.HasValue) //if a job id was specified this is a historical view
            {
                resolvedJobId = jobId.Value; //historical view
            }
            else //it is the most recent job id
            {
                //TEMPORARY hardcoded sample job ID for testing
                resolvedJobId = Guid.Parse("0029AD63-6B71-4BA0-B5BC-65028C4D9786"); //temp normal code
                //resolvedJobId = Guid.Parse("6F256F11-3EDA-409A-A832-20FF67F97B65"); //temp code for stress testing


                //lock (_runLock) //use job ID of latest job
                //{
                //    resolvedJobId = _currentRunJobId ?? GetLatestConversionJobId(connStr);
                //}
            }

            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for the System Exception Log table
            using var cmd = new SqlCommand(@"SELECT [SystemExceptionLogId]
                                             ,[DocumentName]
                                             ,[DocumentBusinessKey]
                                             ,[PropertyListName]
                                             ,[PropertyName]
                                             ,[PropertyValue]
                                             ,[Message]
                                             ,[Source]
                                             ,[Type]
                                             ,[StackTrace]
                                             ,[LogDate]
                                             FROM [Log].[SystemExceptionLog]
                                             WHERE [ConversionJobId] = @JobId
                                             ORDER BY [SystemExceptionLogId];
                                            ", conn);

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = resolvedJobId }); //add jobId for SQL filter

            using var r = cmd.ExecuteReader(); //read the row returned

            var rows = new List<SystemExceptionLogRow>(); //put each row into a list
            while (r.Read()) //go through all rows
            {
                //return JSON
                rows.Add(new SystemExceptionLogRow(
                    SystemExceptionLogId: r.GetInt64(0),
                    DocumentName: r.GetString(1),
                    DocumentBusinessKey: r.GetString(2),
                    PropertyListName: r.GetString(3),
                    PropertyName: r.GetString(4),
                    PropertyValue: r.GetString(5),
                    Message: r.GetString(6),
                    Source: r.GetString(7),
                    Type: r.GetString(8),
                    StackTrace: r.IsDBNull(9) ? null : r.GetString(9),
                    LogDate: r.GetDateTime(10)
                ));
            }

            return Results.Ok(new { jobId = resolvedJobId, count = rows.Count, logs = rows });
        });


        //============================================================================
        //JOB HISTORY (LAST 10) TAB:
        //============================================================================
        //GET endpoint for Job History (10 Most Recent Runs) table
        app.MapGet("/api/job/recent10", () =>
        {
            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for the Job History (10 Most Recent Runs) table
            using var cmd = new SqlCommand(@"SELECT TOP (10) [ConversionJobId]
                                             ,[Status]
                                             ,CONVERT(TIME, ISNULL(EndDateTime, GETDATE()) - StartDateTime) AS [Duration]
                                             ,[StartDateTime]
                                             ,[EndDateTime]
                                             ,[ExecutedBy]
                                             ,[ExceptionErrorCount]
                                             ,[ValidationErrorCount]
                                             FROM [Log].[ConversionJob]
                                             ORDER BY [StartDateTime] DESC;
                                            ", conn);

            using var r = cmd.ExecuteReader(); //read the row returned

            var rows = new List<ConversionJobSummaryRow>(); //put each row into a list
            while (r.Read()) //go through all rows
            {
                //return JSON
                rows.Add(new ConversionJobSummaryRow(
                    r.GetGuid(0), //ConversionJobId
                    r.GetString(1), //Status
                    r.GetTimeSpan(2), //Duration
                    r.GetDateTime(3), //StartDateTime
                    r.IsDBNull(4) ? null : r.GetDateTime(4), //EndDateTime
                    r.IsDBNull(5) ? null : r.GetString(5), //ExecutedBy
                    r.IsDBNull(6) ? 0 : r.GetInt16(6), //ExceptionErrorCount
                    r.IsDBNull(7) ? 0 : r.GetInt16(7) //ValidationErrorCount
                ));
            }

            return Results.Ok(new { count = rows.Count, jobs = rows });

        });


        //============================================================================
        //INITIAL PAGE LOAD:
        //============================================================================
        //starting web server in default browser
        var url = "http://localhost:5000";

        //starting web server without blocking
        var runTask = app.RunAsync();

        //launch browser //To Do: comment out try catch; leave runTask
        try
        {
            Process.Start(new ProcessStartInfo
            { FileName = url, UseShellExecute = true });
        }
        catch
        {
            //ignoring browser launch failures
        }

        runTask.GetAwaiter().GetResult();
    }
}
//END Conversion Control Center BACKEND