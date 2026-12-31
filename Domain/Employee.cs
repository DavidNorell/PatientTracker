using System;

namespace PatientTracker.Domain;

public class Employee
{
  public int Id { get; set; }
  public string FirstName { get; set; } = "";
  public string LastName { get; set; } = "";
  public EmployeeTitle Title { get; set; } = new();
  public int SuperiorEmployeeId { get; set; }
  public string Email { get; set; } = "";
  public string Phone { get; set; } = "";
  public string SocialNumber { get; set; } = "";
  public DateTime CreatedAt { get; set; }
}
