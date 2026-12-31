using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using PatientTracker.Domain;

namespace PatientTracker.Data;

partial class PatientRepository : IPatientRepository
{
  private Vaccination ReadVaccination(OracleDataReader reader)
  {
    return new Vaccination
    {
      Id = reader.GetInt32(0),
      PatientId = reader.GetInt32(1),
      HandlerId = reader.GetInt32(2),
      VaccineId = reader.GetInt32(3),
      CreatedAt = reader.GetDateTime(4)
    };
  }

  public Vaccination GetVaccinationById(int id)
  {
    Vaccination vaccination = new();
    string commandString =
      "SELECT id, name, status, created_at " +
      "FROM vaccinations " +
      "WHERE id = :id";

    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new(commandString, connection);
    command.Parameters.Add("id", id);

    using OracleDataReader reader = command.ExecuteReader();
    if (reader.Read())
    {
      vaccination = ReadVaccination(reader);
    }
    return vaccination;
  }

  public List<Vaccination> GetAllVaccinations()
  {
    List<Vaccination> vaccinations = [];
    string commandString =
      "SELECT id, name, status, created_at " +
      "FROM vaccinations " +
      "ORDER BY id";

    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new(commandString, connection);

    using OracleDataReader reader = command.ExecuteReader();
    while (reader.Read())
    {
      vaccinations.Add(ReadVaccination(reader));
    }
    return vaccinations;
  }

  public List<Vaccination> GetVaccinations(VaccinationQuery query)
  {
    var vaccinations = new List<Vaccination>();

    bool patientIdIsSet = query.PatientId is not null;
    bool handlerIdIsSet = query.HandlerId is not null;
    bool vaccineIdIsSet = query.VaccineId is not null;
    int numberOfConditions = (patientIdIsSet ? 1 : 0) + (handlerIdIsSet ? 1 : 0) + (vaccineIdIsSet ? 1 : 0);

    if (numberOfConditions == 0)
    {
      return GetAllVaccinations();
    }

    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new();
    command.Connection = connection;

    string commandString =
      "SELECT id, name, status, created_at " +
      "FROM vaccinations " +
      "WHERE ";

    if (patientIdIsSet)
    {
      numberOfConditions--;
      commandString += "LOWER(patient_id) = :patient_id ";
      commandString += numberOfConditions > 0 ? "AND " : "";
      command.Parameters.Add("patient_id", query.PatientId);
    }
    if (handlerIdIsSet)
    {
      numberOfConditions--;
      commandString += "LOWER(handler_id) = :handler_id ";
      commandString += numberOfConditions > 0 ? "AND " : "";
      command.Parameters.Add("handler_id", query.HandlerId);
    }
    if (vaccineIdIsSet)
    {
      numberOfConditions--;
      commandString += "LOWER(vaccine_id) = :vaccine_id ";
      commandString += numberOfConditions > 0 ? "AND " : "";
      command.Parameters.Add("vaccine_id", query.VaccineId);
    }

    commandString += "ORDER BY id";
    command.CommandText = commandString;

    using OracleDataReader reader = command.ExecuteReader();
    while (reader.Read())
    {
      vaccinations.Add(ReadVaccination(reader));
    }
    return vaccinations;
  }

  public Result InsertVaccination(Vaccination vaccination)
  {
    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new();
    command.Connection = connection;
    command.CommandText =
      "INSERT INTO vaccinations (patient_id, handler_id, vaccine_id) " +
      "VALUES (:patient_id, :handler_id, :vaccine_id)";
    command.Parameters.Add("patient_id", vaccination.PatientId);
    command.Parameters.Add("handler_id", vaccination.HandlerId);
    command.Parameters.Add("vaccine_id", vaccination.VaccineId);
    command.ExecuteNonQuery();

    return Result.Ok();
  }

  public Result UpdateVaccination(Vaccination vaccination)
  {
    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new();
    command.Connection = connection;
    command.CommandText =
      "UPDATE vaccinations " +
      "SET " +
        "patient_id = :patient_id " +
        "handler_id = :handler_id " +
        "vaccine_id = :vaccine_id " +
      "WHERE id = :id";
    command.Parameters.Add("patient_id", vaccination.PatientId);
    command.Parameters.Add("vaccine_id", vaccination.VaccineId);
    command.Parameters.Add("handler_id", vaccination.HandlerId);
    command.Parameters.Add("id", vaccination.Id);
    command.ExecuteNonQuery();

    return Result.Ok();
  }

  public Result DeleteVaccination(int id)
  {
    using OracleConnection connection = new(_connectionString);
    connection.Open();

    using OracleCommand command = new("DELETE FROM vaccinations WHERE id = :id", connection);
    command.Parameters.Add("id", id);
    command.ExecuteNonQuery();

    return Result.Ok();
  }
}
