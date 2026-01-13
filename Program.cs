/*
 * remove attributes from "Root Document" to "Action" (unnecessary) --> done
 * add queueing for Enable/Disable all checkboxes --> done
 * 
 * need to now simulate a "Run" button, no need to connect to Visual Studio to run process just yet --> done
 * add functionality for stub "Run" button to make all checkboxes unavailable to tamper with while process runs --> done
 * 
 * next would be connecting to SQL server in order to SQL query the desired results to the web page (queries 1 and 2) --> done
 *  move duration column to after status in both query displays --> done
 *  remove jobID column in second query (unnecessary) --> done?
 *  current table on webpage is going to combine with query 2, query 1 will be above it --> done
 *  Source column to Final colum - make right justified and add thousanth separator (1,000 comma) --> done
 *  add step number to query 2 and ensure all columns are shown on webpage from both queries --> done
 *  
 *  job code needs to be extracted from first SELECT statement on line 5 in SQL, then updated as process runs, currently it is hardcoded on line 108 --> done
 *  
 *  
 *  show cells with "Completed" as Green, "Running" as Yellow, and "Failed" as Red (CSS styling)
 *  
 * after this data is able to be retrieved, work on connecting "Run" button to Visual Studio process
 * SQL needs to show only after Run button is selected, and on a refresh Run still needs to be "Running..." while only SQL updates
 * 
 * add a "load check" to check for "Running" to only update the SQL while the process is running and not interupt the Run button's current "Running..." status
 * 
 * no horizontal scrolling in final webpage
 * 
 * maybe change PUT request to not run 28 times but to run for all checkboxes? -- not necessary but could help speed slightly
 */

using System.Xml.Linq; //for editing XML file
using Microsoft.Data.SqlClient; //for connecting to ConversionTerra DB
using System.Data; //for reading query results

namespace XMLInterface;

record StepData( //data for each step, matches to XML file
    string StepName,
    bool Enabled
    /*
    string RootDocument,
    string Workflow,
    string State,
    string Action
    */
);

record SetEnabledRequest(bool Enabled); //allows for PUT request

record JobSummaryRow( //data for query 1
    Guid ConversionJobId,
    string Status,
    TimeSpan Duration,
    DateTime StartDateTime,
    DateTime? EndDateTime,
    string? ExecutedBy,
    int ExceptionErrorCount,
    int ValidationErrorCount
);

record JobStepRow( //data for query 2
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
    private static readonly object _appConfigLock = new(); //for queueing PUT requests (Enable/Disable ALL Checkbox), prevents two requests from editing App.config at the same time

    //helper function for getting the App.config file location for any user
    private static string GetTerraAppConfigPath()
    {
        //varies for each user, returns "C:\Users\[CurrentUser]"
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        return Path.Combine( //creating full path
            userProfile,
            "Documents",
            "SourceControl_gabe",
            "Terra.DataConversion",
            "CED.DataConversion",
            "App.config"
        );
    }

    //helper function to get the most recent job ID
    private static Guid GetLatestConversionJobId(string connStr)
{
    using var conn = new SqlConnection(connStr);
    conn.Open();

    using var cmd = new SqlCommand(@"
        SELECT TOP (1) [ConversionJobId]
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

        //services to assist swagger (dev only)
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build(); //building the app

        var connStr = builder.Configuration.GetConnectionString("ConversionTerra"); //connecting to DB
        //var jobId = Guid.Parse("7E08CABC-448C-408C-8F2C-D562FF98E1F5"); //hardcoded temporarily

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

        app.UseHttpsRedirection(); //changes HTTP to HTTPS requests
        app.UseDefaultFiles(); //using index.html
        app.UseStaticFiles(); //use wwwroot folder


        //GET endpoint for reading steps from App.config
        app.MapGet("/api/config/steps", () =>
        {
            var configPath = GetTerraAppConfigPath(); //helper function used to obtain App.config location

            if (!File.Exists(configPath)) //error check
                return Results.Problem($"Config file not found at: {configPath}");

            var doc = XDocument.Load(configPath); //loading App.config

            var stepsElement = doc.Descendants("steps").FirstOrDefault(); //searching for "steps" within App.config
            if (stepsElement is null) //error check
                return Results.Problem("Could not find any <steps> elements in App.config.");

            //<steps> tag found, now extract information from each <add> child
            var steps = stepsElement.Elements("add")
                .Select(x => new StepData( //create a list of StepData containing all attributes of each step
                    StepName: (string?)x.Attribute("stepName") ?? "",
                    Enabled: string.Equals((string?)x.Attribute("enabled"), "true", StringComparison.OrdinalIgnoreCase)
                    /*
                    RootDocument: (string?)x.Attribute("rootDocument") ?? "",
                    Workflow: (string?)x.Attribute("workflow") ?? "",
                    State: (string?)x.Attribute("state") ?? "",
                    Action: (string?)x.Attribute("action") ?? ""
                    */
                ))
                .Where(s => !string.IsNullOrWhiteSpace(s.StepName)) //filter out entries with no step name
                .ToList(); //create the list

            //return JSON
            return Results.Ok(new
            {
                configPath, //App.config location
                count = steps.Count, //number of steps
                steps //list of all steps
            });
        })
        .WithName("GetConfigSteps"); //naming the endpoint

        //PUT endpoint for switching "enabled" flag on and off
        app.MapPut("/api/config/steps/{stepName}", (string stepName, SetEnabledRequest body) =>
        {
            var configPath = GetTerraAppConfigPath(); //helper function used to obtain App.config location

            if (!File.Exists(configPath)) //error check
                return Results.Problem($"Config file not found at: {configPath}");

            lock (_appConfigLock) //locking App.config during an alteration
            {
                var doc = XDocument.Load(configPath); //loading App.config

                var stepsElement = doc.Descendants("steps").FirstOrDefault(); //searching for "steps" within App.config
                if (stepsElement is null) //error check
                    return Results.Problem("Could not find <steps> element in App.config.");

                var add = stepsElement.Elements("add") //find matching <add> element (step) to stepName from PUT request
                    .FirstOrDefault(x => string.Equals((string?)x.Attribute("stepName"), stepName, StringComparison.OrdinalIgnoreCase));

                if (add is null) //error check if no matching step is found
                    return Results.NotFound($"No step found with stepName='{stepName}'.");

                add.SetAttributeValue("enabled", body.Enabled ? "true" : "false"); //change flag value
                doc.Save(configPath); //save new App.config

            }

            //return JSON
            return Results.Ok(new
            {
                stepName, //name of current step being altered
                enabled = body.Enabled, //new value for "enabled" attribute
            });
        })
        .WithName("SetStepEnabled"); //naming the endpoint

        //test endpoint to test SQL connection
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

        //query 1
        app.MapGet("/api/job/summary", () =>
        {
            //use job ID of latest job
            var jobId = GetLatestConversionJobId(connStr);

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
                return Results.NotFound("No ConversionJob found for that JobId.");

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

        //query 2
        app.MapGet("/api/job/steps", () =>
        {
            //use job ID of latest job
            var jobId = GetLatestConversionJobId(connStr);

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

        app.Run(); //starting web server
    }
}