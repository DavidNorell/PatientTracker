using System.Collections.Generic;

namespace PatientTracker.Domain;

public record VaccinationQuery
{
  public int? PatientId { get; init; }
  public int? HandlerId { get; init; }
  public int? VaccineId { get; init; }
  // public DateTime? CreatedAt { get; init; }
}

public record TestResultQuery
{
  public int? SampleId { get; init; }
  public string? TestType { get; init; }
  public int? ResultValue { get; init; }
  // public DateTime? RecordedAt { get; set; }
}

public record PatientQuery
{
  public string? FirstName { get; init; }
  public string? LastName { get; init; }
  public string? Email { get; init; }
  public string? Phone { get; init; }
}

public interface IPatientRepository
{
  Patient GetPatientById(int id);
  List<Patient> GetAllPatients();
  List<Patient> GetPatients(PatientQuery query);

  TestResult GetTestResultById(int id);
  List<TestResult> GetAllTestResults();
  List<TestResult> GetTestResults(TestResultQuery query);

  Vaccination GetVaccinationById(int id);
  List<Vaccination> GetAllVaccinations();
  List<Vaccination> GetVaccinations(VaccinationQuery query);

  Result InsertPatient(Patient patient);
  Result UpdatePatient(Patient patient);
  Result DeletePatient(int id);

  Result InsertTestResult(TestResult testResult);
  Result UpdateTestResult(TestResult testResult);
  Result DeleteTestResult(int id);

  Result InsertVaccination(Vaccination vaccination);
  Result UpdateVaccination(Vaccination vaccination);
  Result DeleteVaccination(int id);
}
