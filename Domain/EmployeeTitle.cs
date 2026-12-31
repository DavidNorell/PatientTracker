namespace PatientTracker.Domain;

public struct EmployeeTitle(string code)
{
  public string Code { get; set; } = code;
  public string DisplayName { get; set; } = code switch
  {
    "DOCTOR" => "Doctor",
    "SURGEON" => "Surgeon",
    "NURSE" => "Nurse",
    "RECEPTIONIST" => "Receptionist",
    _ => string.Format("unkown code: '{0}'", code),
  };
}
