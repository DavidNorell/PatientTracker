using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using PatientTracker.Domain;

namespace PatientTracker.Data;

partial class PatientRepository : IPatientRepository
{
  private TestResult ReadTestResult(OracleDataReader reader)
  {
    return new TestResult
    {
      Id = reader.GetInt32(0),
      SampleId = reader.GetInt32(1),
      TestType = reader.GetString(2),
      ResultValue = reader.GetInt32(3),
      CreatedAt = reader.GetDateTime(4)
    };
  }

  public TestResult GetTestResultById(int id)
  {
    TestResult testResult = new();
    string commandString =
      "SELECT id, name, status, created_at " +
      "FROM test_results " +
      "WHERE id = :id";

    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new(commandString, connection);
    command.Parameters.Add("id", id);

    using OracleDataReader reader = command.ExecuteReader();
    if (reader.Read())
    {
      testResult = ReadTestResult(reader);
    }
    return testResult;
  }

  public List<TestResult> GetAllTestResults()
  {
    List<TestResult> testResults = [];
    string commandString =
      "SELECT id, name, status, created_at " +
      "FROM testResults " +
      "ORDER BY id";

    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new(commandString, connection);

    using OracleDataReader reader = command.ExecuteReader();
    while (reader.Read())
    {
      testResults.Add(ReadTestResult(reader));
    }
    return testResults;
  }

  public List<TestResult> GetTestResults(TestResultQuery query)
  {
    var testResults = new List<TestResult>();

    bool sampleIdIsSet = query.SampleId is not null;
    bool testTypeIsSet = query.TestType is not null;
    int numberOfConditions = (sampleIdIsSet ? 1 : 0) + (testTypeIsSet ? 1 : 0);

    if (numberOfConditions == 0)
    {
      return GetAllTestResults();
    }

    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new();
    command.Connection = connection;

    string commandString =
      "SELECT id, name, status, created_at " +
      "FROM testResults " +
      "WHERE ";

    if (sampleIdIsSet)
    {
      numberOfConditions--;
      commandString += "LOWER(sample_id) = :sample_id ";
      commandString += numberOfConditions > 0 ? "AND " : "";
      command.Parameters.Add("sample_id", query.SampleId);
    }
    if (testTypeIsSet)
    {
      numberOfConditions--;
      commandString += "LOWER(test_type) = :test_type ";
      commandString += numberOfConditions > 0 ? "AND " : "";
      command.Parameters.Add("test_type", query.TestType);
    }

    commandString += "ORDER BY id";
    command.CommandText = commandString;

    using OracleDataReader reader = command.ExecuteReader();
    while (reader.Read())
    {
      testResults.Add(ReadTestResult(reader));
    }
    return testResults;
  }

  public Result InsertTestResult(TestResult testResult)
  {
    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new();
    command.Connection = connection;
    command.CommandText =
      "INSERT INTO test_results (sample_id, test_type, result_value) " +
      "VALUES (:sample_id, :test_type, :result_value)";
    command.Parameters.Add("sample_id", testResult.SampleId);
    command.Parameters.Add("test_type", testResult.TestType);
    command.Parameters.Add("result_value", testResult.ResultValue);
    command.ExecuteNonQuery();

    return Result.Ok();
  }

  public Result UpdateTestResult(TestResult testResult)
  {
    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new();
    command.Connection = connection;
    command.CommandText =
      "UPDATE testResults " +
      "SET " +
        "sample_id = :sample_id " +
        "test_type = :test_type " +
        "result_value = :result_value " +
      "WHERE id = :id";
    command.Parameters.Add("sample_id", testResult.SampleId);
    command.Parameters.Add("test_type", testResult.TestType);
    command.Parameters.Add("result_value", testResult.ResultValue);
    command.Parameters.Add("id", testResult.Id);
    command.ExecuteNonQuery();

    return Result.Ok();
  }

  public Result DeleteTestResult(int id)
  {
    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new("DELETE FROM test_results WHERE id = :id", connection);
    command.Parameters.Add("id", id);
    command.ExecuteNonQuery();

    return Result.Ok();
  }
}
