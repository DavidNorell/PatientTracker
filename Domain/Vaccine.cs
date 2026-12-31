namespace PatientTracker.Domain;

public class Vaccine
{
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public int TargetDiseaseId { get; set; }
  public int ProviderId { get; set; }
};
