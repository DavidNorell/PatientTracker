using System;

namespace PatientTracker.Domain;

public class Sample
{
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public EmployeeTitle Title { get; set; } = new();
  public DateTime CreatedAt { get; set; }
}
