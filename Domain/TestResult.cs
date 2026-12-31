using System;

namespace PatientTracker.Domain;

public class TestResult
{
  public int Id { get; set; }
  public int SampleId { get; set; }
  public string TestType { get; set; } = "";
  public int ResultValue { get; set; }
  public DateTime CreatedAt { get; set; }
}
