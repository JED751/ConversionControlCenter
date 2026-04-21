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
 * SQL needs to show only after Run button is selected --> done
 * on a refresh Run still needs to be "Running..." while only SQL updates even when switching between tabs and process is still running
 * add a "load check" to check for "Running" to only update the SQL while the process is running and not interupt the Run button's current "Running..." status
 *
 * add functionality to automatically open browser with URL "http://localhost:5000" --> done
 *
 * Tabs Functionality: make sure upon refresh we stay in the same tab
 *  1. Config Tab --> done
 *  Enabled, Step Number, Step Name, include Run button --> done
 *      flags get changed, then Run button is clicked --> done
 *  
 *  2. Conversion Jobs Summary Tab --> done
 *  No Run button --> done
 *  rest of the attributes in second table --> done
 *  add Refresh button Conversion Job Summary that updates SQL manually from user
 *  
 *  3. Last 10 Runs Information "Job History", - show last 10 runs
 *  first return 10 recent results --> done --> done
 *  reuse SQl query but with 10 instead of 1 --> done
 *  make job ID's hyperlink to lead to page for that individual job (Tab 2)
 *
 * CSS styling:
 * style the page with sample CSS shared
 * show cells with "Completed" as Green, "Running" as Yellow, and "Failed" as Red (CSS styling) --> done
 * no horizontal scrolling in final webpage
 * 
 * maybe change PUT request to not run 28 times but to run for all checkboxes? -- not necessary but could help speed slightly --> done since we switched over to using SQL instead of App.config
 * 
 * clean up frontend and backend for PROD, for version 1.0
 * 
 * find a way to make it so if we are in DEBUG we use the debug exe file and RELEASE we use the release one --> done
 * 
 * need to alter second table wihin second tab to show columns in relation to the SQL query shared, ex add Step Name and things like that, also need a Pending status in a white cell as well --> done
 * make it so upon a refresh the current tab stays the same and doesn't default to Config tab
 * need to make it so SQL updates automatically or is the only thing that updates upon a refresh button hit, keep Run button showing Running... status upon a refresh --> done
 * make it so when clicking Run then second tab is switched to automatically --> done
 * go through CSS links and try to parse out style similar to other website

 * todo:
 * 
 * 1.
 * add Refresh button Conversion Job Summary that updates SQL manually from user --> done
 * 
 * 2.
 * CSS styling:
 *  style the page with sample CSS shared, no horizontal scrolling in final webpage
 *  add toggle for development's sake (or just toggle within actual code)
 *  all tables: left justify --> almost done, put status back under Enable ALL checkbox --> done
 *  table 1 tab 1: make columns more narrow --> done
 *  make Refresh button look like Run button --> done
 *  Exception and Validation on Table 1 Tab 2 need to be right justified --> done
 *  for new error tables:
 *      ensure tables do not overlap outside of white background box --> done? need to check with Error tables
 *      if refresh is too far right due to new tables, make left justified directly underneath "Conversion Job Summary" table title --> done
 *  center checkboxes in Enabled column in Config table tab 1
 *  make entire rows in Config table clickable instead of just checkboxes
 *  tables still spill out when tab is only half of the monitor width
 *      potential fix is to have horizontal scrolling only within white background cell that only shows up when overall tab width gets smaller than its normal width
 *  
 * 3.
 * error tables for tab 2:
 * refresh exacly like Tables 1 and 2 do on Tab 2 --> done
 * make frontend tables --> done
 * create backend endpoints to fetch SQL data --> done
 * create frontend endpoint and connect with backend endpoint to display that data --> done
 *  3rd table: SELECT * FROM [ConversionPZD].[Log].[ValidationLog] WHERE [ConversionJobId] = @ConversionJobId ORDER BY [ValidationLogId]
 *      exclude ConversionJobId attribute, make sure message attribute wraps to give more vertical length than horizontal length
 *  
 *  4th table: SELECT * FROM [ConversionPZD].[Log].[SystemExceptionLog] WHERE [ConversionJobId] = @ConversionJobId ORDER BY [SystemExceptionLogId]
 *      exclude ConversionJobId attribute, make sure message and stack trace attribute wraps to give more vertical length than horizontal length
 *      
 * when testing for formatting, use these queries:
 *  
  SELECT TOP (1000) [ValidationLogId]
      ,[DocumentName]
      ,[DocumentBusinessKey]
      ,[PropertyListName]
      ,[PropertyName]
      ,[PropertyValue]
      ,[Message]
      ,[ErrorCode]
      ,[ErrorSeverity]
      ,[LogDate]
  FROM [ConversionPZD].[Log].[ValidationLog] WHERE [ConversionJobId] = '2C71D1A8-176B-4109-90A1-D1DBE239E1D2' ORDER BY [ValidationLogId]


  SELECT TOP (1000) [SystemExceptionLogId]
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
  FROM [ConversionPZD].[Log].[SystemExceptionLog] WHERE [ConversionJobId] = '74FFB0CF-A7F1-4D74-8CB6-56CFD2AB2D6E' ORDER BY [SystemExceptionLogId]
 *  
 *  
 * 4. change checkRunStatusUntilDone on frontend from recursive to prevent memory issues to another method so that jobs running all night will not cause an issue --> done
 *      look into: potential While Loop or similar behavior to While Loop, need to ensure browser refresh does not interupt check for Run button status --> done
 *      also make sure final refresh upon run completion still occurs even after browser refresh, both final refresh and Run button status update live in the same area --> done
 *      notes: checkStatusUntilDone might not have normal functionality in terms of recursive calls, setTimeout unwinds the stack each time, need to investigate further --> done
 *      need to fix browser refresh issues by introducing new functions or modifying old ones, still need to decide --> done
 * 
 * 5.
 * make it so when clicking Run then second tab is switched to automatically, instant is fine --> done
 * 
 * 6.
 * make it so console window for actual conversion exe shows up and not just the console window for the actual site --> done
 * current issue is the changing of the flags in ProcessStartInfo to have the desired console window popup is making it so the Run returns before the actual Run is complete --> done
 * need to investigate about these flags further to ensure they have the correct values and we get the desired console window to pop up --> done
 *  fix implemented, output is no longer redirected to useless variables, and instead shows on the console
 * 
 * 7.
 * Tabs Functionality: make sure upon refresh we stay in the same tab --> done
 *  idea: use localStorage key value pair to store current tab information index, ex. 1, 2, 3 corresponding to Config, ConvJobSum, JobHist
 *  decided to only use URL hashes, localStorage is unnecessary and is currently only being used for Run status updates
 * 
 * 8. 
 * "Reset Job" Button, same behavior as Run button added directly next to row in summary table in tab 2 --> done
 *  only shows up if status is Running and has same behavior as Run button --> done
 *  dont need these first two lines:
 *  DECLARE @ConversionJobId UNIQUEIDENTIFIER		
    SELECT @ConversionJobId = [ConversionJobId] FROM [ConversionPZD].[Log].[ConversionJob] WHERE [StartDateTime] = (SELECT MAX([StartDateTime]) FROM [ConversionPZD].[Log].[ConversionJob])
 

    UPDATE	[Log].[ConversionJob]
    SET		[Status] = 'Failed - Unhandled Exception',
		    [EndDateTime] = GETDATE()
    WHERE	[ConversionJobId] = @ConversionJobId
		    AND [Status] = 'Running'
 
    UPDATE	[Log].[ConversionJobStep]
    SET		[Status] = 'Failed - Unhandled Exception',
		    [EndDateTime] = GETDATE()
    WHERE	[ConversionJobId] = @ConversionJobId
		    AND [Status] = 'Running'
 * 
 * display button in line with row 1st and only row within CJSum and only display CSS wise to user if Status in that row is "Running" --> done
 * make sure follows same frontend disabled behavior as Run button does --> done
 * 
 * 9.
 * add [Action] column to Config table
 * rows with Action as "na" should be empty
 * add drop down to values within Config table that have PossibleActions values
 *  put drop down arrow inside of [Action] td
 *  options on drop down for each row are dependent on | separated values within [PossibleActions] column
 * 
 * 10.
 *  make job ID's hyperlink to lead to page for that individual job (Tab 2), make sure to refresh SQL for tab 2 whenever a hyperlink is clicked --> done
 *  within Job History Tab:
 *      make each job code into a hyperlink and once clicked leads to Tab 2 for that specific job code --> done
 *      might be better to set up new endpoints that use similar logic to the current endpoints for tab 2 but with a job code specified in the endpoint URL --> done
 *      this is to avoid changing the way tab 2 initially displays its information since we have logic that gets the most recent job code by default that we don't want to mess up --> done
 *      add indicator that user is currently within a historcal view when a hyperlink is clicked on and Tab 2 opens --> done
 * 
 * 11.
 * add current DB name after C3 Dashboard - "" within header row --> done
 *  SQL for that value: SELECT DB_NAME() --> done
 *
 * 12. 
 * add filter option to Validation Log and System Exception Log tables
 * can be accomplished with drop down boxes on top of the corresponding table, but look into potential better alternatives first
 * filter criteria:
 *  want to be able to filter by second column to second to last column on both tables
 *  want to be able to filter by multiple columns at a time: ex. we filter by Document Name and it shows rows matching for that column, then we go to another filter and also filter by Property List Name
 *  to also show rows with matching Document Name AND Property List Name
 *  need to look into normal display for a multi column filter on a table on other sites
 *  make sure filtering is done by "like" so matches are found that are similar and not only exact
 *  additions to this user story:
 *      add a "clear filters" button that clears all current inputs in all textboxes to reset filtering
 *      combining most recent and historical versions of Validation Log endpoints/System exception log endpoints
 *
 * potential addition(s):
 * keep final reload of tables after Run is done? --> ask if necessary/useful --> done
 * might be slightly difficult to implement but possibly a drop down menu on the site that reads all of the DB names from SQL server --> not in scope
 *  then user can select from these and path in GetDataConversionExePath function automatically changes and user is now running jobs in desired DB
 * 
 * 
 * Final:
 * search for all "ConversionPZD" --> should ONLY live in appsettings.json
 * delete sample data from [ValidationLog] and [SystemExceptionLog] once we validate we can return data from them --> done
 * check over all SQL and verify it is proper formatting
 * check over endpoint URLs and ensure they are accurate and make sense
 * check use of @ConversionJobID and @JobID in SQL variables to ensure all are consistent
 * check over use of ? NULL within records at top of file to ensure NULLS are handled properly 
 *  note: left join causes more attributes to need ? even if they arent actually marked NULL in SQL server
 * for frontend remove uneccesary CSS
 * tab 2 tables have globals to prevent double SQL loads, check if tab 1 and 3 tables would also benefit from their own globals
 * clean up two Conversion Job Summary endpoints JSON data to have names of columns before return type instead of in comments, similar to how other endpoints handle JSON
 * clean up frontend and backend for PROD, for version 1.0
 */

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

record ConfigRow( //used in Config table in Config tab
    string StepName,
    int StepOrder,
    bool Enabled,
    string Action,
    string? PossibleActions
);

record ConversionJobSummaryRow( //used in Conversion Job Summary table in Conversion Job Summary tab AND in Job History (10 Most Recent Runs) table in Job History (Last 10) tab
    Guid ConversionJobId,
    string Status,
    TimeSpan Duration,
    DateTime StartDateTime,
    DateTime? EndDateTime,
    string? ExecutedBy,
    int ExceptionErrorCount,
    int ValidationErrorCount
);

record ConversionJobStepRow( //used in Conversion Job Steps table in Conversion Job Summary tab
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

record ValidationLogRow( //used in Validation Log table in Conversion Job Summary tab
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

record SystemExceptionLogRow( //used in System Exception Log table in Conversion Job Summary tab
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
    private static readonly object _toggleLock = new(); //for queueing PUT/POST requests, prevents two requests from overiding each other if clicked too quickly

    private static readonly object _runLock = new(); //for preventing double Runs
    private static bool _isRunInProgress = false; //run status information
    private static Guid? _currentRunJobId = null; //current job code

    //extra run information not currently in use
    private static int? _lastExitCode = null;
    private static DateTime? _lastRunStarted = null;
    private static DateTime? _lastRunEnded = null;
    private static string? _lastStdOut = null;
    private static string? _lastStdErr = null;

    //helper function for getting the path of the data conversion exe
    private static string GetDataConversionExePath() //To Do: configure
    {
        #if DEBUG
                return @"C:\C3\MAL\DataConversion\Debug\net8.0\CED.DataConversion.exe";
        #elif RELEASE
                return @"C:\C3\MAL\DataConversion\Release\net8.0\CED.DataConversion.exe";
        #endif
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

        var result = cmd.ExecuteScalar(); //store result

        if (result == null || result == DBNull.Value)
            throw new InvalidOperationException("No ConversionJobId found in [Log].[ConversionJob].");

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
        //GET endpoint for Conversion Job Summary Table in Conversion Job Summary Tab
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
            using var cmd = new SqlCommand(@"SELECT TOP (1) [ConversionJobId]
                                            ,[Status]
                                            ,CONVERT(TIME, ISNULL(EndDateTime, GETDATE()) - StartDateTime) AS [Duration]
                                            ,[StartDateTime]
                                            ,[EndDateTime]
                                            ,[ExecutedBy]
                                            ,[ExceptionErrorCount]
                                            ,[ValidationErrorCount]
                                            FROM [Log].[ConversionJob]
                                            WHERE [ConversionJobId] = @JobId
                                            ORDER BY [StartDateTime] DESC;
                                           ", conn);

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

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

        //POST endpoint to reset latest job stuck Running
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

            //open DB connection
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
                var affected = cmd.ExecuteNonQuery();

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

        //GET endpoint for Conversion Job Steps Table in Conversion Job Summary Tab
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

            //SQL query for all job's statuses including Pending status functionality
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

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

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

            return Results.Ok(new { jobId, count = rows.Count, steps = rows });
        });

        ////GET endpoint for Validation Log Table
        //app.MapGet("/api/job/validation", () =>
        //{
        //    //use job ID of latest job
        //    //Guid jobId;
        //    //lock (_runLock)
        //    //{
        //    //    jobId = _currentRunJobId ?? GetLatestConversionJobId(connStr);
        //    //}

        //    //TEMPORARY JOB ID FOR [Log].[ValidationLog]: 5A4C3992-9597-433A-8D2D-5487C2BF42B2
        //    //TEMPORARY JOB ID FOR [Log].[ValidationLog] STRESS TESTING: 2C71D1A8-176B-4109-90A1-D1DBE239E1D2
        //    var jobId = Guid.Parse("2C71D1A8-176B-4109-90A1-D1DBE239E1D2"); //comment out for DB jobID


        //    //connect to DB
        //    using var conn = new SqlConnection(connStr);
        //    conn.Open();

        //    //SQL query for the Validation Log table
        //    using var cmd = new SqlCommand(@"SELECT [ValidationLogId]
        //                                     ,[DocumentName]
        //                                     ,[DocumentBusinessKey]
        //                                     ,[PropertyListName]
        //                                     ,[PropertyName]
        //                                     ,[PropertyValue]
        //                                     ,[Message]
        //                                     ,[ErrorCode]
        //                                     ,[ErrorSeverity]
        //                                     ,[LogDate]
        //                                     FROM [Log].[ValidationLog]
        //                                     WHERE [ConversionJobId] = @JobId
        //                                     ORDER BY [ValidationLogId];
        //                                    ", conn);

        //    cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

        //    using var r = cmd.ExecuteReader(); //read the row returned

        //    var rows = new List<ValidationLogRow>(); //put each row into a list
        //    while (r.Read()) //go through all rows
        //    {
        //        //return JSON
        //        rows.Add(new ValidationLogRow(
        //            ValidationLogId: r.GetInt64(0),
        //            DocumentName: r.GetString(1),
        //            DocumentBusinessKey: r.GetString(2),
        //            PropertyListName: r.GetString(3),
        //            PropertyName: r.GetString(4),
        //            PropertyValue: r.GetString(5),
        //            Message: r.GetString(6),
        //            ErrorCode: r.GetString(7),
        //            ErrorSeverity: r.GetString(8),
        //            LogDate: r.GetDateTime(9)
        //        ));
        //    }

        //    return Results.Ok(new { jobId, count = rows.Count, logs = rows });
        //});

        //GET endpoint for Validation Log Table, optional parameter job id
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
                resolvedJobId = Guid.Parse("0029AD63-6B71-4BA0-B5BC-65028C4D9786");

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
        app.MapGet("/api/job/system-exception", () =>
        {
            //use job ID of latest job
            Guid jobId;
            lock (_runLock)
            {
                jobId = _currentRunJobId ?? GetLatestConversionJobId(connStr);
            }

            ////TEMPORARY JOB ID FOR [Log].[SystemExceptionLog]: 74FFB0CF-A7F1-4D74-8CB6-56CFD2AB2D6E
            //var jobId = Guid.Parse("74FFB0CF-A7F1-4D74-8CB6-56CFD2AB2D6E"); //comment out for DB jobID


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

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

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

            return Results.Ok(new { jobId, count = rows.Count, logs = rows });
        });


        //============================================================================
        //JOB HISTORY (LAST 10) TAB:
        //============================================================================
        //GET endpoint for Job History (10 Most Recent Runs) Table
        app.MapGet("/api/job/recent10", () =>
        {
            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for 10 most recent jobs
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

        //GET endpoint for Conversion Job Summary Table for a specific clicked job ID from Job History Tab
        app.MapGet("/api/job/{jobId}/summary", (Guid jobId) =>
        {
            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for job summary (historical version)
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

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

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

        //GET endpoint for Conversion Job Steps Table for a specific clicked job ID from Job History Tab
        app.MapGet("/api/job/{jobId}/steps", (Guid jobId) =>
        {
            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for all job's statuses including Pending status functionality (historical version)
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

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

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

            return Results.Ok(new { jobId, count = rows.Count, steps = rows });
        });

        ////GET endpoint for Validation Log Table for a specific clicked job ID from Job History Tab
        //app.MapGet("/api/job/{jobId}/validation", (Guid jobId) =>
        //{
        //    //connect to DB
        //    using var conn = new SqlConnection(connStr);
        //    conn.Open();

        //    //SQL query for the Validation Log table (historical version)
        //    using var cmd = new SqlCommand(@"SELECT [ValidationLogId]
        //                                     ,[DocumentName]
        //                                     ,[DocumentBusinessKey]
        //                                     ,[PropertyListName]
        //                                     ,[PropertyName]
        //                                     ,[PropertyValue]
        //                                     ,[Message]
        //                                     ,[ErrorCode]
        //                                     ,[ErrorSeverity]
        //                                     ,[LogDate]
        //                                     FROM [Log].[ValidationLog]
        //                                     WHERE [ConversionJobId] = @JobId
        //                                     ORDER BY [ValidationLogId];
        //                                    ", conn);

        //    cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

        //    using var r = cmd.ExecuteReader(); //read the row returned

        //    var rows = new List<ValidationLogRow>(); //put each row into a list
        //    while (r.Read()) //go through all rows
        //    {
        //        //return JSON
        //        rows.Add(new ValidationLogRow(
        //            ValidationLogId: r.GetInt64(0),
        //            DocumentName: r.GetString(1),
        //            DocumentBusinessKey: r.GetString(2),
        //            PropertyListName: r.GetString(3),
        //            PropertyName: r.GetString(4),
        //            PropertyValue: r.GetString(5),
        //            Message: r.GetString(6),
        //            ErrorCode: r.GetString(7),
        //            ErrorSeverity: r.GetString(8),
        //            LogDate: r.GetDateTime(9)
        //        ));
        //    }

        //    return Results.Ok(new { jobId, count = rows.Count, logs = rows });
        //});

        //GET endpoint for System Exception Log Table for a specific clicked job ID from Job History Tab
        app.MapGet("/api/job/{jobId}/system-exception", (Guid jobId) =>
        {
            //connect to DB
            using var conn = new SqlConnection(connStr);
            conn.Open();

            //SQL query for the System Exception Log table (historical version)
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

            cmd.Parameters.Add(new SqlParameter("@JobId", SqlDbType.UniqueIdentifier) { Value = jobId }); //add jobId for SQL filter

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

            return Results.Ok(new { jobId, count = rows.Count, logs = rows });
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