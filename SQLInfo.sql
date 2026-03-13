USE [ConversionTerra]

DECLARE @ConversionJobId UNIQUEIDENTIFIER = '7E08CABC-448C-408C-8F2C-D562FF98E1F5'

--SELECT @ConversionJobId = [ConversionJobId] FROM [ConversionTerra].[Log].[ConversionJob] WHERE [StartDateTime] = (SELECT MAX([StartDateTime]) FROM [ConversionTerra].[Log].[ConversionJob])

SELECT [Duration] = CONVERT(TIME,ISNULL([EndDateTime],GETDATE()) - [StartDateTime]),* FROM [ConversionTerra].[Log].[ConversionJob] WHERE [ConversionJobId] = @ConversionJobId ORDER BY [StartDateTime] DESC

SELECT [Duration] = CONVERT(TIME,ISNULL([EndDateTime],GETDATE()) - [StartDateTime]),* FROM [ConversionTerra].[Log].[ConversionJobStep] WHERE [ConversionJobId] = @ConversionJobId ORDER BY [StartDateTime] DESC

SELECT * FROM [ConversionTerra].[Log].[ValidationLog] WHERE [ConversionJobId] = @ConversionJobId ORDER BY [ValidationLogId]

SELECT * FROM [ConversionTerra].[Log].[SystemExceptionLog] WHERE [ConversionJobId] = @ConversionJobId ORDER BY [SystemExceptionLogId]

/* All Records 
SELECT 
[ConversionJobId],
[DocumentName],
[StartDateTime],
[EndDateTime],
[Duration] = CONVERT(TIME,ISNULL([EndDateTime],GETDATE()) - [StartDateTime]),
[DocumentRecordCount]
FROM [ConversionTerra].[Log].[ConversionJobStep] 
ORDER BY [StartDateTime] DESC
*/

/*
SELECT 
[StepNumber],
[StepName],
[DocumentName],
[StartDateTime],
[EndDateTime],
[Duration] = CONVERT(TIME,ISNULL([EndDateTime],GETDATE()) - [StartDateTime]),
[Status],
[SourceRecordCount],
[DocumentRecordCount],
[WorkflowRecordCount],
[FinalRecordCount]
FROM [ConversionTerra].[Log].[ConversionJobStep] 
WHERE StartDateTime >= '2025-08-07 21:00:00.001'
ORDER BY [StartDateTime] DESC
*/


-- CODE FOR TESTING REFRESH JOB BUTTON:
-- getting top rows of each table and sorting by start time desc to get most recent ones to get job ID
SELECT TOP (1) [ConversionJobId]
              ,[Status]
			  ,[StartDateTime]
			  ,[EndDateTime]
			  ,[ExecutedBy]
			  ,[ExceptionErrorCount]
			  ,[ValidationErrorCount]
			  FROM [ConversionMAL].[Log].[ConversionJob]
              ORDER BY StartDateTime DESC;

SELECT TOP (3) [ConversionJobId]
			  ,[StepNumber]
			  ,[StepName]
			  ,[DocumentName]
			  ,[Status]
			  ,[StartDateTime]
			  ,[EndDateTime]
			  ,[SourceRecordCount]
			  ,[DocumentRecordCount]
			  ,[WorkflowRecordCount]
			  ,[FinalRecordCount]
			  ,[ExceptionErrorCount]
			  ,[ValidationErrorCount]
			  FROM [ConversionMAL].[Log].[ConversionJobStep]
			  ORDER BY StartDateTime DESC, StepNumber ASC;

-- job code to experiment with: 95F6F9F8-3300-4D21-94DE-21A511CD546C
DECLARE @JobId UNIQUEIDENTIFIER = '95F6F9F8-3300-4D21-94DE-21A511CD546C'

-- selecting rows with that job code only
SELECT * FROM [ConversionMAL].[Log].[ConversionJob] WHERE [ConversionJobId] = @JobId;

SELECT * FROM [ConversionMAL].[Log].[ConversionJobStep] WHERE [ConversionJobId] = @JobId;

---- saving end dates of rows in both tables so they can be restored
---- summary table
--DECLARE @SummaryEndDate DATETIME;
--SELECT @SummaryEndDate = [EndDateTime]
--FROM [ConversionMAL].[Log].[ConversionJob]
--WHERE [ConversionJobId] = @JobId;

---- steps table
--DECLARE @StepEndDates TABLE
--(
--    ConversionJobId UNIQUEIDENTIFIER,
--    StepNumber INT,
--    EndDateTime DATETIME
--);
--INSERT INTO @StepEndDates (ConversionJobId, StepNumber, EndDateTime)
--SELECT [ConversionJobId], [StepNumber], [EndDateTime]
--FROM [ConversionMAL].[Log].[ConversionJobStep]
--WHERE ConversionJobId = @JobId;


-- updating Summary table to Running status
UPDATE [ConversionMAL].[Log].[ConversionJob] SET [Status] = 'Running' 
WHERE [ConversionJobId] = @JobId 
AND [Status] = 'Completed';

-- updating Steps table to Running status
UPDATE [ConversionMAL].[Log].[ConversionJobStep] SET [Status] = 'Running' 
WHERE [ConversionJobId] = @JobId
AND [Status] = 'Completed';


-- backend endpoint updates 'Running' summary and steps to 'Failed - Unhandled Exception' at a POST call for '/api/job/reset-latest'


-- putting summary table and steps table back to 'Completed'
UPDATE [ConversionMAL].[Log].[ConversionJob] SET [Status] = 'Completed' 
WHERE [ConversionJobId] = @JobId
AND [Status] = 'Failed - Unhandled Exception';


UPDATE [ConversionMAL].[Log].[ConversionJobStep] SET [Status] = 'Completed' 
WHERE [ConversionJobId] = @JobId
AND [Status] = 'Failed - Unhandled Exception';
