namespace PatientTracker.Domain;

public struct PatientStatus(string code)
{
  public string Code { get; set; } = code;
  public string DisplayName { get; set; } = code switch
  {
    "RECEIVED" => "Received",
    "SCHEDULED" => "Scheduled",
    "IN_TREATMENT" => "In treatment",
    "DISCHARGED" => "Discharged",
    "DECEASED" => "Deceased",
    _ => string.Format("unkown code: '{0}'", code),
  };
}
