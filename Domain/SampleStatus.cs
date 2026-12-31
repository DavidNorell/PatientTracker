namespace PatientTracker.Domain;

public struct SampleStatus(string code)
{
  public string Code = code;
  public string DisplayName = code switch
  {
    "RECEIVED" => "Received",
    "IN_PROGRESS" => "In progress",
    "HANDLED" => "Handled",
    _ => string.Format("Unkown code '{0}'", code),
  };
}
