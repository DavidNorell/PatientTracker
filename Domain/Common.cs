namespace PatientTracker.Domain;

public readonly struct Result
{
  public bool IsSuccess { get; }
  public string Error { get; }
  public static Result Ok() => new Result(true, "");
  public static Result Fail(string error) => new Result(false, error);
  public Result(bool isSuccess, string error) { IsSuccess = isSuccess; Error = error; }
}
