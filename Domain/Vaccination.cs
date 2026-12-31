using System;

namespace PatientTracker.Domain;

public class Vaccination
{
  public int Id { get; set; }
  public int PatientId { get; set; }
  public int HandlerId { get; set; }
  public int VaccineId { get; set; }
  public DateTime CreatedAt { get; set; }
};
