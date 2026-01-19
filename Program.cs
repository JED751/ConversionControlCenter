/*
 * remove attributes from "Root Document" to "Action" (unnecessary) --> done
 * add queueing for Enable/Disable all checkboxes --> done
 * 
 * need to now simulate a "Run" button, no need to connect to Visual Studio to run process just yet --> done
 * add functionality for stub "Run" button to make all checkboxes unavailable to tamper with while process runs --> done
 * 
 * next would be connecting to SQL server in order to SQL query the desired results to the web page (queries 1 and 2) --> done
 *  move duration column to after status in both query displays --> done
 *  remove jobID column in second query (unnecessary) --> done
 *  current table on webpage is going to combine with query 2, query 1 will be above it --> done
 *  Source column to Final colum - make right justified and add thousanth separator (1,000 comma) --> done
 *  add step number to query 2 and ensure all columns are shown on webpage from both queries --> done
 *  
 *  job code needs to be extracted from first SELECT statement on line 5 in SQL, then updated as process runs, currently it is hardcoded on line 108 --> done
 *  
 * 
 * after this data is able to be retrieved, work on connecting "Run" button to Visual Studio process --> done
 * now work on connecting checkboxes to SQL table instead of reading from the App.config, focus on indivudual clicks for now and worry about enable ALL later on --> done
 * SQL needs to show only after Run button is selected, and on a refresh Run still needs to be "Running..." while only SQL updates
 * add a "load check" to check for "Running" to only update the SQL while the process is running and not interupt the Run button's current "Running..." status
 *
 * add functionality to automatically open browser with URL "http://localhost:5000" --> done
 *
 * Tabs Functionality: make sure upon refresh we stay in the same tab
 *  1. Config Tab
 *  Enabled, Step Number, Step Name, include Run button
 *      flags get changed, then Run button is clicked, 
 *  
 *  2. Conversion Jobs Summary Tab
 *  No Run button, rest of the attributes in second table
 *  
 *  3. Last 10 Runs Information "Job History", - show last 10 runs
 *  first return 10 recent results --> done
 *  reuse SQl query but with 10 instead of 1
 *  make job ID's hyperlink to lead to page for that individual job (Tab 2)
 *  move to its own tab
 *
 * CSS styling:
 * style the page with sample CSS shared
 * show cells with "Completed" as Green, "Running" as Yellow, and "Failed" as Red (CSS styling) --> done
 * no horizontal scrolling in final webpage
 * 
 * maybe change PUT request to not run 28 times but to run for all checkboxes? -- not necessary but could help speed slightly --> done since we switched over to using SQL instead of App.config
 * 
 * clean up frontend and backend for PROD
 * 
 * Installations Needed:
 * ASP.NET Framework within Visual Studio
 * NuGet Package: Microsoft.Data.SqlClient
 */

using Microsoft.Data.SqlClient; //for connecting to ConversionTerra DB
using System.Data; //for reading query results
using System.Diagnostics; //for executing CED.DataConversion, launching application in default browser automatically
//using System.Xml.Linq; //for editing XML file


namespace XMLInterface;

//record StepData( //data for each step, matches to XML file
//    string StepName,
//    bool Enabled
//    /*
//    string RootDocument,
//    string Workflow,
//    string State,
//    string Action
//    */
//);
record SetEnabledRequest(bool Enabled); //allows for PUT request

record ConversionStepRow( //data for each step, matches to [ConversionTerra].[Log].[ConversionStep] table
    string StepName,
    int StepOrder,
    bool Enabled
);

record JobSummaryRow( //data for query 1, matches to [ConversionTerra].[Log].[ConversionJob] table
    Guid ConversionJobId,
    string Status,
    TimeSpan Duration,
    DateTime StartDateTime,
    DateTime? EndDateTime,
    string? ExecutedBy,
    int ExceptionErrorCount,
    int ValidationErrorCount
);

record JobStepRow( //data for query 2, matches to [ConversionTerra].[Log].[ConversionJobStep] table
    Guid ConversionJobId,
    int StepNumber,
    string StepName,
    string? DocumentName,
    string Status,
    TimeSpan Duration,
    DateTime StartDateTime,
    DateTime? EndDateTime,
    int SourceRecordCount,
    int DocumentRecordCount,
    int WorkflowRecordCount,
    int FinalRecordCount,
    int ExceptionErrorCount,
    int ValidationErrorCount
);

public class Program
{
    //private static readonly object _appConfigLock = new(); //for queueing PUT requests (Enable/Disable ALL Checkbox), prevents two requests from editing App.config at the same time
    private static readonly object _toggleLock = new(); //for queueing PUT requests (Enable/Disable ALL Checkbox), prevents two requests from overiding each other if clicked too quickly

    private static readonly object _runLock = new(); //for preventing double Runs
    private static bool _isRunInProgress = false; //run information
    private static int? _lastExitCode = null;
    private static DateTime? _lastRunStarted = null;
    private static DateTime? _lastRunEnded = null;
    private static string? _lastStdOut = null;
    private static string? _lastStdErr = null;
    private static Guid? _currentRunJobId = null;

    //HELPER FUNCTIONS:
    ////helper function for getting the App.config file location for any user
    //private static string GetTerraAppConfigPath()
    //{
    //    //varies for each user, returns "C:\Users\[CurrentUser]"
    //    var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    //    return Path.Combine( //creating full path
    //        userProfile,
    //        "Documents",
    //        "SourceControl_gabe",
    //        "Terra.DataConversion",
    //        "CED.DataConversion",
    //        "App.config"
    //    );
    //}

    //helper function for getting the path of the data conversion exe
    private static string GetDataConversionExePath()
    {
        //path: @"C:\Users\[CurrentUser]\Documents\SourceControl_gabe\Terra.DataConversion\CED.DataConversion\bin\Debug\CED.DataConversion.exe";

        //varies for each user, returns "C:\Users\[CurrentUser]"
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        return Path.Combine(
            userProfile,
            "Documents",
            "SourceControl_gabe",
            "Terra.DataConversion",
            "CED.DataConversion",
            "bin",
            "Debug",
            "CED.DataConversion.exe"
        );
    }

    //helper function to get the most recent job ID from DB
    private static Guid GetLatestConversionJobId(string connStr)
    {
        //open DB connection
        using var conn = new SqlConnection(connStr);
        conn.Open();

        //find most recent job and return it
        using var cmd = new SqlCommand(@"SELECT TOP (1) [ConversionJobId]
                                        FROM [Log].[ConversionJob]
                                        ORDER BY [StartDateTime] DESC;
                                       ", conn);

        var result = cmd.ExecuteScalar();

        if (result == null || result == DBNull.Value)
            throw new InvalidOperationException("No ConversionJobId found in [Log].[ConversionJob].");

        return (Guid)result;
    }

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args); //ASP.NET Core app builder

        /*
        //services to assist swagger (dev only)
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        */

        var app = builder.Build(); //building the app

        var connStr = builder.Configuration.GetConnectionString("ConversionTerra") ?? throw new InvalidOperationException("Missing connection string for 'ConversionTerra'"); //getting connection string for DB connection
        //var jobId = Guid.Parse("7E08CABC-448C-408C-8F2C-D562FF98E1F5"); //comment out for DB jobID

        /*
        //swagger usage (dev only)
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                //sample endpoint for swagger to display, not important for end user
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "XMLInterface v1");
            });
        }
        */

        //app.UseHttpsRedirection(); //changes HTTP to HTTPS requests
        app.UseDefaultFiles(); //using index.html
        app.UseStaticFiles(); //use wwwroot folder

        //GET endpoint to test SQL connection
        app.MapGet("/api/sql/test", () =>
        {
            var connStr = builder.Configuration.GetConnectionString("ConversionTerra");

            using var conn = new SqlConnection(connStr);
            conn.Open();

            using var cmd = new SqlCommand("SELECT DB_NAME()", conn);
            var dbName = cmd.ExecuteScalar()?.ToString();

            return Results.Ok(new
            {
                //return connection status and DB name to user
                connected = true,
                database = dbName
            });
        });

        //STEPS & CHECKBOXES ENDPOINTS:
        ////GET endpoint for reading steps from App.config
        //app.MapGet("/api/config/steps", () =>
        //{
        //    var configPath = GetTerraAppConfigPath(); //helper function used to obtain App.config location

        //    if (!File.Exists(configPath)) //error check
        //        return Results.Problem($"Config file not found at: {configPath}");

        //    var doc = XDocument.Load(configPath); //loading App.config

        //    var stepsElement = doc.Descendants("steps").FirstOrDefault(); //searching for "steps" within App.config
        //    if (stepsElement is null) //error check
        //        return Results.Problem("Could not find any <steps> elements in App.config.");

        //    //<steps> tag found, now extract information from each <add> child
        //    var steps = stepsElement.Elements("add")
        //        .Select(x => new StepData( //create a list of StepData containing all attributes of each step
        //            StepName: (string?)x.Attribute("stepName") ?? "",
        //            Enabled: string.Equals((string?)x.Attribute("enabled"), "true", StringComparison.OrdinalIgnoreCase)
        //            /*
        //            RootDocument: (string?)x.Attribute("rootDocument") ?? "",
        //            Workflow: (string?)x.Attribute("workflow") ?? "",
        //            State: (string?)x.Attribute("state") ?? "",
        //            Action: (string?)x.Attribute("action") ?? ""
        //            */
        //        ))
        //        .Where(s => !string.IsNullOrWhiteSpace(s.StepName)) //filter out entries with no step name
        //        .ToList(); //create the list

        //    //return JSON
        //    return Results.Ok(new
        //    {
        //        configPath, //App.config location
        //        count = steps.Count, //number of steps
        //        steps //list of all steps
        //    });
        //})
        //.WithName("GetConfigSteps"); //naming the endpoint

        //GET endpoint for reading steps from DB
        app.MapGet("/api/steps", () =>
        {
            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //find steps and return them
            using var cmd = new SqlCommand(@"SELECT StepName, StepOrder, Enabled
                                            FROM [Log].[ConversionStep]
                                            ORDER BY StepOrder ASC;
                                           ", conn);

            using var r = cmd.ExecuteReader();

            var rows = new List<ConversionStepRow>();
            while (r.Read())
            {
                rows.Add(new ConversionStepRow(
                    StepName: r.GetString(0),
                    StepOrder: r.GetInt16(1),
                    Enabled: r.GetBoolean(2)
                ));
            }

            return Results.Ok(new { count = rows.Count, steps = rows });
        });

        ////PUT endpoint for switching "enabled" flag on and off for a step
        //app.MapPut("/api/config/steps/{stepName}", (string stepName, SetEnabledRequest body) =>
        //{
        //    var configPath = GetTerraAppConfigPath(); //helper function used to obtain App.config location

        //    if (!File.Exists(configPath)) //error check
        //        return Results.Problem($"Config file not found at: {configPath}");

        //    lock (_appConfigLock) //locking App.config during an alteration
        //    {
        //        var doc = XDocument.Load(configPath); //loading App.config

        //        var stepsElement = doc.Descendants("steps").FirstOrDefault(); //searching for "steps" within App.config
        //        if (stepsElement is null) //error check
        //            return Results.Problem("Could not find <steps> element in App.config.");

        //        var add = stepsElement.Elements("add") //find matching <add> element (step) to stepName from PUT request
        //            .FirstOrDefault(x => string.Equals((string?)x.Attribute("stepName"), stepName, StringComparison.OrdinalIgnoreCase));

        //        if (add is null) //error check if no matching step is found
        //            return Results.NotFound($"No step found with stepName='{stepName}'.");

        //        add.SetAttributeValue("enabled", body.Enabled ? "true" : "false"); //change flag value
        //        doc.Save(configPath); //save new App.config

        //    }

        //    //return JSON
        //    return Results.Ok(new
        //    {
        //        stepName, //name of current step being altered
        //        enabled = body.Enabled, //new value for "enabled" attribute
        //    });
        //})
        //.WithName("SetStepEnabled"); //naming the endpoint

        //PUT endpoint for switching "enabled" flag on and off for one step in DB
        app.MapPut("/api/steps/{stepName}", (string stepName, SetEnabledRequest body) =>
        {
            lock (_toggleLock) //preventing collisions
            {
                //connect to DB
                using var conn = new SqlConnection(connStr);
                conn.Open();

                //update current step and return results
                using var cmd = new SqlCommand(@"UPDATE [Log].[ConversionStep]
                                                SET Enabled = @Enabled
                                                WHERE StepName = @StepName;
                                               ", conn);

                cmd.Parameters.Add(new SqlParameter("@Enabled", SqlDbType.Bit) { Value = body.Enabled });
                cmd.Parameters.Add(new SqlParameter("@StepName", SqlDbType.NVarChar, 255) { Value = stepName });

                var affected = cmd.ExecuteNonQuery();

                if (affected == 0)
                    return Results.NotFound($"No row found in [Log].[ConversionStep] with StepName='{stepName}'."); //error check

                return Results.Ok(new { stepName, enabled = body.Enabled });
            }
        });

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
                                            SET Enabled = @Enabled;
                                           ", conn);

                cmd.Parameters.Add(new SqlParameter("@Enabled", SqlDbType.Bit) { Value = body.Enabled });

                var affected = cmd.ExecuteNonQuery();
                return Results.Ok(new { enabled = body.Enabled, updatedRows = affected });
            }
        });

        //MAIN SQL QUERIES:
        //query 1 job summary
        app.MapGet("/api/job/summary", () =>
        {
            //use job ID of latest job
            Guid jobId;
            lock (_runLock)
            {
                jobId = _currentRunJobId ?? GetLatestConversionJobId(connStr);
            }

            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for job summary
            using var cmd = new SqlCommand(@"SELECT TOP (1)
                                            ConversionJobId,
                                            Status,
                                            CONVERT(TIME, ISNULL(EndDateTime, GETDATE()) - StartDateTime) AS Duration,
                                            StartDateTime,
                                            EndDateTime,
                                            ExecutedBy,
                                            ExceptionErrorCount,
                                            ValidationErrorCount
                                            FROM [Log].[ConversionJob]
                                            WHERE ConversionJobId = @JobId
                                            ORDER BY StartDateTime DESC;
                                           ", conn);

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

            using var r = cmd.ExecuteReader(); //read the row returned
            if (!r.Read())
                return Results.NotFound("No ConversionJob found for that JobId."); //error check

            //return JSON
            var row = new JobSummaryRow(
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

        //query 2 all job steps statuses
        app.MapGet("/api/job/steps", () =>
        {
            //use job ID of latest job
            Guid jobId;
            lock (_runLock)
            {
                jobId = _currentRunJobId ?? GetLatestConversionJobId(connStr);
            }

            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for all job's statuses
            using var cmd = new SqlCommand(@"SELECT
                                            ConversionJobId,
                                            StepNumber,
                                            StepName,
                                            DocumentName,
                                            Status,
                                            CONVERT(TIME, ISNULL(EndDateTime, GETDATE()) - StartDateTime) AS Duration,
                                            StartDateTime,
                                            EndDateTime,
                                            SourceRecordCount,
                                            DocumentRecordCount,
                                            WorkflowRecordCount,
                                            FinalRecordCount,
                                            ExceptionErrorCount,
                                            ValidationErrorCount
                                            FROM [Log].[ConversionJobStep]
                                            WHERE ConversionJobId = @JobId
                                            ORDER BY StartDateTime DESC;
                                           ", conn);

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

            using var r = cmd.ExecuteReader(); //read the row returned

            var rows = new List<JobStepRow>(); //put each row into a list
            while (r.Read()) //go through all rows
            {
                //return JSON
                rows.Add(new JobStepRow(
                    r.GetGuid(0), //ConversionJobId
                    r.GetInt16(1), //StepNumber
                    r.GetString(2), //StepName
                    r.IsDBNull(3) ? null : r.GetString(3), //DocumentName
                    r.GetString(4), //Status
                    r.GetTimeSpan(5), //Duration
                    r.GetDateTime(6), //StartDateTime
                    r.IsDBNull(7) ? null : r.GetDateTime(7), //EndDateTime
                    r.IsDBNull(8) ? 0 : r.GetInt32(8), //SourceRecordCount
                    r.IsDBNull(9) ? 0 : r.GetInt32(9), //DocumentRecordCount
                    r.IsDBNull(10) ? 0 : r.GetInt32(10), //WorkflowRecordCount
                    r.IsDBNull(11) ? 0 : r.GetInt32(11), //FinalRecordCount
                    r.IsDBNull(12) ? 0 : r.GetInt16(12), //ExceptionErrorCount
                    r.IsDBNull(13) ? 0 : r.GetInt16(13) //ValidationErrorCount
                ));
            }

            return Results.Ok(new { jobId, count = rows.Count, steps = rows });
        });

        //query 3 job summary (10 most recent) for Job History Tab
        app.MapGet("/api/job/recent10", () =>
        {
            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for 10 most recent jobs
            using var cmd = new SqlCommand(@"SELECT TOP (10) 
                                             ConversionJobId,
                                             Status,
                                             CONVERT(TIME, ISNULL(EndDateTime, GETDATE()) - StartDateTime) AS Duration,
                                             StartDateTime,
                                             EndDateTime,
                                             ExecutedBy,
                                             ExceptionErrorCount,
                                             ValidationErrorCount
                                             FROM [Log].[ConversionJob]
                                             ORDER BY StartDateTime DESC;
                                            ", conn);

            using var r = cmd.ExecuteReader(); //read the row returned

            var rows = new List<JobSummaryRow>(); //put each row into a list
            while (r.Read()) //go through all rows
            {
                //return JSON
                rows.Add(new JobSummaryRow(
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
        
        //RUN BUTTON FUNCTIONALITY:
        //POST endpoint to start the conversion process once user clicks "Run"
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
                    UseShellExecute = false,
                    CreateNoWindow = false, //hiding console window
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };

                var p = new Process { StartInfo = psi };
                p.Start();

                _ = Task.Run(async () =>
                {
                    try
                    {
                        var stdoutTask = p.StandardOutput.ReadToEndAsync();
                        var stderrTask = p.StandardError.ReadToEndAsync();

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

                        await p.WaitForExitAsync(); //exe finished

                        //update Run variables
                        var stdout = await stdoutTask;
                        var stderr = await stderrTask;
                        lock (_runLock)
                        {
                            _lastExitCode = p.ExitCode;
                            _lastRunEnded = DateTime.Now;
                            _isRunInProgress = false;
                            _lastStdOut = stdout;
                            _lastStdErr = stderr;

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
                            _lastStdErr = (_lastStdErr ?? "") + "\n[XMLInterface runner error] " + ex;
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

        //GET endpoint to lock UI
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

        //starting web server in default browser
        var url = "http://localhost:5000";

        //starting web server without blocking
        var runTask = app.RunAsync();

        //launch browser once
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