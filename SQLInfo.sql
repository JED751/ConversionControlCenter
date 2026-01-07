SQL:
USE [ConversionTerra]

DECLARE @ConversionJobId UNIQUEIDENTIFIER = '7E08CABC-448C-408C-8F2C-D562FF98E1F5'

-- SELECT @ConversionJobId = [ConversionJobId] FROM [ConversionTerra].[Log].[ConversionJob] WHERE [StartDateTime] = (SELECT MAX([StartDateTime]) FROM [ConversionTerra].[Log].[ConversionJob])

SELECT [Duration] = CONVERT(TIME,ISNULL([EndDateTime],GETDATE()) - [StartDateTime]),* FROM [ConversionTerra].[Log].[ConversionJob] WHERE [ConversionJobId] = @ConversionJobId ORDER BY [StartDateTime] DESC

SELECT [Duration] = CONVERT(TIME,ISNULL([EndDateTime],GETDATE()) - [StartDateTime]),* FROM [ConversionTerra].[Log].[ConversionJobStep] WHERE [ConversionJobId] = @ConversionJobId ORDER BY [StartDateTime] DESC

SELECT * FROM [ConversionTerra].[Log].[ValidationLog] WHERE [ConversionJobId] = @ConversionJobId ORDER BY [ValidationLogId]

SELECT * FROM [ConversionTerra].[Log].[SystemExceptionLog] WHERE [ConversionJobId] = @ConversionJobId ORDER BY [SystemExceptionLogId]

/*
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