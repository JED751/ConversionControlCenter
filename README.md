# Conversion Control Center (C3)

Conversion Control Center, also referred to as C3, is an internal web dashboard used to manage and monitor data conversion jobs. The application provides a browser-based interface for enabling and disabling conversion steps, starting a conversion run, viewing job status information, resetting stuck runs, reviewing recent job history, and inspecting/filtering validation and system exception logs.

## Overview

C3 is built as a lightweight ASP.NET Core web application with a static HTML/CSS/JavaScript frontend. The backend connects to the internal conversion SQL Server database and exposes API endpoints used by the frontend dashboard.

The dashboard includes three main sections:

1. **Config**
   - View all conversion steps.
   - Enable or disable individual steps.
   - Enable or disable all steps at once.
   - View and update step actions.
   - Start a conversion run.

2. **Conversion Job Summary**
   - View the latest conversion job summary.
   - View conversion job step details.
   - View validation log records.
   - View system exception log records.
   - Filter validation and system exception logs by multiple columns.
   - Reset a job if it is stuck in a running state.

3. **Job History**
   - View the 10 most recent conversion jobs.
   - Click a job ID to load a historical view of that specific job.
   - Return to the latest job by clicking Refresh on the summary tab.

## Requirements

The following are required to run the application:

- Visual Studio
- ASP.NET Core / .NET 8
- Access to the internal conversion SQL Server database
- NuGet package:
  - `Microsoft.Data.SqlClient`

## Project Structure

```text
ConversionControlCenter/
│
├── wwwroot/
│   └── index.html
├── Program.cs
├── appsettings.json
```

## Configuration

### Database Connection

The SQL Server connection string should be stored in `appsettings.json`.

Example:

```json
{
  "ConnectionStrings": {
    "ConversionDB": "Server=SERVER_NAME;Database=ConversionDATABASE_NAME;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Conversion Executable Path

The backend uses different executable paths depending on whether the project is running in Debug or Release mode.

Example:

```csharp
#if DEBUG
    return @"C:\C3\DB_SUFFIX\DataConversion\Debug\net8.0\CED.DataConversion.exe";
#elif RELEASE
    return @"C:\C3\DB_SUFFIX\DataConversion\Release\net8.0\CED.DataConversion.exe";
#endif
```

In this example, `DB_SUFFIX` should be replaced with the appropriate conversion database/project folder name.
Update these paths as needed for the local machine or deployment environment.

## Usage

### Starting the Application

1. Open the project in Visual Studio.
2. Confirm the database connection string is correct in `appsettings.json`.
3. Confirm the conversion executable path is correct in `Program.cs`.
4. Run the application.

The application starts on:

```text
http://localhost:5000
```

The browser should open automatically when the application starts.

## Dashboard Tabs

### Config Tab

The Config tab is used to control which conversion steps are enabled before running a job.

Available actions:

- Enable or disable individual steps.
- Enable or disable all steps using the main checkbox.
- Change a step action using the dropdown when available.
- Start a conversion job using the Run button.

When a conversion job is running, the UI locks to prevent changes while the job is in progress.

### Conversion Job Summary Tab

The Conversion Job Summary tab displays information about the latest job by default.

This tab includes:

- Conversion Job Summary table
- Conversion Job Steps table
- Validation Log table
- System Exception Log table

Clicking the Refresh button reloads the latest job data from SQL Server.

If a job is stuck with a `Running` status, the Reset Job button will become available to update the job and any running job steps to:

```text
Failed - Unhandled Exception
```

### Job History Tab

The Job History tab displays the 10 most recent conversion jobs.

Clicking a job ID opens that job in the Conversion Job Summary tab as a historical view. A historical view notice appears to show that the data being viewed is for a selected older job instead of the latest job.

Clicking Refresh returns the dashboard to the latest job.

## Filtering

The Validation Log and System Exception Log tables include filter text boxes under the table headers.

Filtering supports:

- Multiple columns at the same time.
- Partial matches.
- Case-insensitive matching.
- Debounced filtering for better performance on larger tables.

The Reset Filters button on each log table clears all filter inputs and shows all rows again.

## Backend API Endpoints

### General

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/sql/test` | Tests the SQL connection and returns the current database name. |

### Config

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/steps` | Returns all conversion steps. |
| `PUT` | `/api/steps/{stepName}/checkbox` | Enables or disables one conversion step. |
| `PUT` | `/api/config/steps/toggleAll` | Enables or disables all conversion steps. |
| `PUT` | `/api/steps/{stepName}/action` | Updates the action value for one conversion step. |

### Run Control

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/run/start` | Starts the conversion executable. |
| `GET` | `/api/run/status` | Returns whether a conversion run is currently in progress. |

### Job Data

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/job/summary` | Returns the latest job summary. |
| `GET` | `/api/job/summary?jobId={jobId}` | Returns the summary for a specific historical job. |
| `GET` | `/api/job/steps` | Returns step details for the latest job. |
| `GET` | `/api/job/steps?jobId={jobId}` | Returns step details for a specific historical job. |
| `GET` | `/api/job/validation` | Returns validation logs for the latest job. |
| `GET` | `/api/job/validation?jobId={jobId}` | Returns validation logs for a specific historical job. |
| `GET` | `/api/job/system-exception` | Returns system exception logs for the latest job. |
| `GET` | `/api/job/system-exception?jobId={jobId}` | Returns system exception logs for a specific historical job. |
| `GET` | `/api/job/recent10` | Returns the 10 most recent conversion jobs. |
| `POST` | `/api/job/reset-latest` | Resets the latest running job if it is stuck. |

## Notes

- The frontend uses plain HTML, CSS, and JavaScript.
- The backend uses ASP.NET Core minimal API endpoints.
- SQL Server access is handled through `Microsoft.Data.SqlClient`.
- The UI locks while a conversion job is running to prevent step changes during execution.
- The latest job is loaded by default unless a specific historical job ID is selected.
- Validation and system exception log filters reset when a new job is loaded.
- Browser refesh keeps context of current tab being viewed.

## Usage Checklist

Before using the app:

- Confirm the connection string is correct.
- Confirm the Debug and Release executable paths are correct.
- Remove any temporary test job IDs if present. Temporary values should be denoted by "TEMPORARY".
- Confirm only `appsettings.json` contains environment-specific database names.
- Confirm all output paths are set correctly in both the ConversionControlCenter project and any sibling projects within Visual Studio.

## Contributing

For any suggestions or questions, please email mitchell.lipnitsky@collierseng.com with 'Conversion Control Center' included in the subject line.

## License

© 2026 Colliers Engineering & Design. All rights reserved.

Developed for Colliers Engineering & Design.

Primary Developer: Mitchell Lipnitsky
