using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System;

using PatientTracker.Domain;

namespace PatientTracker.ViewModels;

public partial class PatientViewModel : ViewModelBase
{
  [ObservableProperty]
  private Patient _patient = new();

  [ObservableProperty]
  private ObservableCollection<TestResult> _testResults = [];

  [ObservableProperty]
  private ObservableCollection<Vaccination> _vaccinations = [];

  [ObservableProperty]
  private TestResult? _selectedTestResult;

  [ObservableProperty]
  private Vaccination? _selectedVaccination;

  [ObservableProperty]
  private string _testResultErrorText = "";

  private readonly Action _goBack;

  public PatientViewModel(Patient patient, Action goBack = null)
  {
    _goBack = goBack ?? (() => { });
    Patient = patient;
    Console.WriteLine("PatientViewModel created");
  }


  [RelayCommand]
  private void GoBack() => _goBack();

  public void SetPatient(Patient patient)
  {
    Patient = patient;
  }

  partial void OnSelectedTestResultChanged(TestResult? value)
  {
    if (value is null)
    {
      return;
    }
  }

  private void LoadTestResults()
  {
    TestResults = new ObservableCollection<TestResult>(_repo.GetAllTestResults());
    Console.WriteLine("Loading test results - count: " + TestResults.Count);
  }

  [RelayCommand]
  private void AddTestResult()
  {
    // if (SelectedReferenceSample is null)
    // {
    //   TestResultErrorText = "Need to selecta reference sample";
    //   return;
    // }
    // if (string.IsNullOrWhiteSpace(TestResultValueInput) && !TestResultValueInput.All(char.IsNumber))
    // {
    //   TestResultErrorText = "Test result value must be a number";
    //   return;
    // }
    // if (string.IsNullOrWhiteSpace(TestTypeInput))
    // {
    //   TestResultErrorText = "Test result type cannot be blank";
    //   return;
    // }

    // TestResult testResult = new()
    // {
    //   SampleId = SelectedReferenceSample.Id,
    //   TestType = TestTypeInput,
    //   ResultValue = int.Parse(TestResultValueInput),
    // };

    // Console.WriteLine("Adding test result: " + testResult.TestType);
    // var result = _repo.InsertTestResult(testResult);

    // if (result.IsSuccess)
    // {
    //   SelectedReferenceSample = null;
    //   TestResultValueInput = "";
    //   TestTypeInput = "";
    //   TestResultErrorText = "";
    //   LoadTestResults();
    // }
    // else
    // {
    //   TestResultErrorText = result.Error;
    // }
  }

  [RelayCommand]
  private void UpdateTestResult()
  {
    // if (SelectedTestResult is null)
    // {
    //   TestResultErrorText = "Invalid test result selection";
    //   return;
    // }

    // if (SelectedReferenceSample is null)
    // {
    //   TestResultErrorText = "No reference sample selected";
    //   return;
    // }
    // if (string.IsNullOrWhiteSpace(TestResultValueInput) && !TestResultValueInput.All(char.IsNumber))
    // {
    //   TestResultErrorText = "Test result value must be a number";
    //   return;
    // }
    // if (string.IsNullOrWhiteSpace(TestTypeInput))
    // {
    //   TestResultErrorText = "Test result type cannot be blank";
    //   return;
    // }

    // TestResult updatedTestResult = SelectedTestResult;
    // updatedTestResult.SampleId = SelectedReferenceSample.Id;
    // updatedTestResult.TestType = TestTypeInput;
    // updatedTestResult.ResultValue = int.Parse(TestResultValueInput);

    // Console.WriteLine("Updating test result with ID: " + updatedTestResult.Id);
    // var result = _repo.UpdateTestResult(updatedTestResult);

    // if (result.IsSuccess)
    // {
    //   SelectedReferenceSample = null;
    //   TestResultValueInput = "";
    //   TestTypeInput = "";
    //   TestResultErrorText = "";
    //   LoadTestResults();
    // }
    // else
    // {
    //   TestResultErrorText = result.Error;
    // }
  }

  [RelayCommand]
  private void DeleteTestResult()
  {
    // if (SelectedTestResult is null)
    // {
    //   TestResultErrorText = "Invalid testResult selection";
    //   return;
    // }

    // int id = SelectedTestResult.Id;

    // Console.WriteLine("Removing testResult with ID: " + id);
    // var result = _repo.DeleteTestResult(id);

    // if (result.IsSuccess)
    // {
    //   SelectedReferenceSample = null;
    //   TestResultValueInput = "";
    //   TestTypeInput = "";
    //   TestResultErrorText = "";
    //   LoadTestResults();
    // }
    // else
    // {
    //   TestResultErrorText = result.Error;
    // }
  }

  [RelayCommand]
  private void RefreshTestResults() => LoadTestResults();
}
