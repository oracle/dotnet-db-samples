using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.SQLScriptExecution;

// This sample shows how to use ODP.NET SQL Script Execution with an Oracle Database.
// Requires ODP.NET Core and ODP.NET SQL Script Execution (Oracle.ManagedDataAccess.SQLScriptExecution).
// The SQL and PL/SQL script is loaded from any stream-based source such as a file or cloud storage.
// Parameters can be loaded from a stream source or OracleParameterCollection.
// Output returns as a JSON string.

string filePath = @"OracleScript.sql";
StreamReader stream = new StreamReader(filePath);

// Enter in your DB user id, password, and data source
string? connStr = "User Id=<USER ID>; Password=<PASSWORD>; Data Source=<DATA SOURCE>";

OracleConnection conn = new OracleConnection(connStr);
conn.Open();
OracleCommand cmd = conn.CreateCommand();

// JSON file with input parameters 
StreamReader jsonParams = new StreamReader(@"Parameters.json");
cmd.SetParametersForExecuteStatements(jsonParams);

// Set error option behavior to continue on error 
OracleStatementExecutionSettings settings = new OracleStatementExecutionSettings();
settings.ExecutionOption = OracleExecutionOption.ContinueOnError;

string results = cmd.ExecuteStatements(stream, settings);
// Results returned in JSON format

// Output JSON results to console window
Console.WriteLine(results);
