using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using PatientTracker.Domain;
using System;

namespace PatientTracker.Data;

partial class PatientRepository : IPatientRepository
{
  private readonly string _connectionString;
  public readonly List<EmployeeTitle> ValidEmployeeTitles = [];
  public readonly List<PatientStatus> ValidPatientStatuses = [];

  public PatientRepository()
  {
    _connectionString = "User Id=david;Password=pandornas_revanch;Data Source=localhost:1521/FREEPDB1";

    OracleConfiguration.BindByName = true;

    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new();
    command.Connection = connection;
    command.CommandText = "SELECT code FROM patient_statuses";

    using (OracleDataReader reader = command.ExecuteReader())
    {
      while (reader.Read())
      {
        ValidPatientStatuses.Add(new PatientStatus(reader.GetString(0)));
      }
    }

    command.CommandText = "SELECT code FROM titles";

    using (OracleDataReader reader = command.ExecuteReader())
    {
      while (reader.Read())
      {
        ValidEmployeeTitles.Add(new EmployeeTitle(reader.GetString(0)));
      }
    }

    Console.WriteLine("Number of valid patient statuses: " + ValidPatientStatuses.Count);
    Console.WriteLine("Number of valid employee titles: " + ValidEmployeeTitles.Count);
  }

  private Patient ReadPatient(OracleDataReader reader)
  {
    return new Patient
    {
      Id = reader.GetInt32(0),
      FirstName = reader.GetString(1),
      LastName = reader.GetString(2),
      Status = new PatientStatus(reader.GetString(3)),
      Email = reader.GetString(4),
      Phone = reader.GetString(5),
      SocialNumber = reader.GetString(6),
      LastUpdated = reader.GetDateTime(7),
      CreatedAt = reader.GetDateTime(8)
    };
  }

  public Patient GetPatientById(int id)
  {
    Patient patient = new();
    string commandString =
      "SELECT id, first_name, last_name, patient_status, email, phone, social_number, last_updated, created_at " +
      "FROM patients " +
      "WHERE id = :id " +
      "ORDER BY id";

    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new(commandString, connection);
    command.Parameters.Add("id", id);

    using OracleDataReader reader = command.ExecuteReader();
    if (reader.Read())
    {
      patient = ReadPatient(reader);
    }
    return patient;
  }

  public List<Patient> GetAllPatients()
  {
    List<Patient> patients = [];
    string commandString =
      "SELECT id, first_name, last_name, patient_status, email, phone, social_number, last_updated, created_at " +
      "FROM patients " +
      "ORDER BY id";

    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new(commandString, connection);

    using OracleDataReader reader = command.ExecuteReader();
    while (reader.Read())
    {
      patients.Add(ReadPatient(reader));
    }
    return patients;
  }

  public List<Patient> GetPatients(PatientQuery query)
  {
    var patients = new List<Patient>();

    bool firstNameIsSet = query.FirstName is not null;
    bool lastNameIsSet = query.LastName is not null;
    bool emailIsSet = query.Email is not null;
    bool phoneIsSet = query.Phone is not null;
    int numberOfConditions = (firstNameIsSet ? 1 : 0) + (lastNameIsSet ? 1 : 0) + (emailIsSet ? 1 : 0) + (phoneIsSet ? 1 : 0);

    if (numberOfConditions == 0)
    {
      return GetAllPatients();
    }

    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new();
    command.Connection = connection;

    string commandString =
      "SELECT id, name, status, created_at " +
      "FROM patients " +
      "WHERE ";

    if (firstNameIsSet)
    {
      numberOfConditions--;
      commandString += "LOWER(first_name) = :first_name ";
      commandString += numberOfConditions > 0 ? "AND " : "";
      command.Parameters.Add("first_name", query.FirstName);
    }
    if (lastNameIsSet)
    {
      numberOfConditions--;
      commandString += "LOWER(last_name) = :first_name ";
      commandString += numberOfConditions > 0 ? "AND " : "";
      command.Parameters.Add("last_name", query.LastName);
    }
    if (emailIsSet)
    {
      numberOfConditions--;
      commandString += "LOWER(email) = :email ";
      commandString += numberOfConditions > 0 ? "AND " : "";
      command.Parameters.Add("email", query.Email);
    }
    if (phoneIsSet)
    {
      numberOfConditions--;
      commandString += "LOWER(phone) = :phone ";
      commandString += numberOfConditions > 0 ? "AND " : "";
      command.Parameters.Add("phone", query.Phone);
    }

    commandString += "ORDER BY id";
    command.CommandText = commandString;

    using OracleDataReader reader = command.ExecuteReader();
    while (reader.Read())
    {
      patients.Add(ReadPatient(reader));
    }
    return patients;
  }

  public Result InsertPatient(Patient patient)
  {
    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new();
    command.Connection = connection;
    command.CommandText =
      "INSERT INTO patients (first_name, last_name, status, email, phone, social_number) " +
      "VALUES (:first_name, :last_name, :status, :email, :phone, :social_number)";
    command.Parameters.Add("first_name", patient.FirstName);
    command.Parameters.Add("last_name", patient.LastName);
    command.Parameters.Add("status", patient.Status.Code);
    command.Parameters.Add("email", patient.Email);
    command.Parameters.Add("phone", patient.Phone);
    command.Parameters.Add("social_number", patient.SocialNumber);
    command.ExecuteNonQuery();

    return Result.Ok();
  }

  public Result UpdatePatient(Patient patient)
  {
    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new();
    command.Connection = connection;
    command.CommandText =
      "UPDATE patients " +
      "SET " +
        "first_name = :first_name " +
        "last_name = :last_name " +
        "status = :status " +
        "email = :email " +
        "phone = :phone " +
        "social_number = :social_number " +
      "WHERE id = :id";
    command.Parameters.Add("first_name", patient.FirstName);
    command.Parameters.Add("last_name", patient.LastName);
    command.Parameters.Add("status", patient.Status.Code);
    command.Parameters.Add("email", patient.Email);
    command.Parameters.Add("phone", patient.Phone);
    command.Parameters.Add("social_number", patient.SocialNumber);
    command.Parameters.Add("id", patient.Id);
    command.ExecuteNonQuery();

    return Result.Ok();
  }

  public Result DeletePatient(int id)
  {
    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new("DELETE FROM patients WHERE id = :id", connection);
    command.Parameters.Add("id", id);
    command.ExecuteNonQuery();

    return Result.Ok();
  }
}
