using System;

namespace PatientTracker.Domain;

public class Patient
{
  public int Id { get; set; }
  public string FirstName { get; set; } = "";
  public string LastName { get; set; } = "";
  public PatientStatus Status { get; set; } = new();
  public string Email { get; set; } = "";
  public string Phone { get; set; } = "";
  public string SocialNumber { get; set; } = "";
  public DateTime LastUpdated { get; set; }
  public DateTime CreatedAt { get; set; }
}
