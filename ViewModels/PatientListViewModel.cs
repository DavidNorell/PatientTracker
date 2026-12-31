using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System;

using PatientTracker.Domain;

namespace PatientTracker.ViewModels;

public partial class PatientListViewModel : ViewModelBase
{
  [ObservableProperty]
  private ObservableCollection<Patient> _patients = [];

  [ObservableProperty]
  private Patient? _selectedPatient;

  [ObservableProperty]
  private string _patientErrorText = "";

  [ObservableProperty]
  private bool _patientIsSelected = false;

  private readonly Action<ObservableObject> _navigate;
  private readonly Action _goBack;

  partial void OnSelectedPatientChanged(Patient? value)
  {
    PatientIsSelected = value is not null;
  }

  public PatientListViewModel(Action<ObservableObject> navigate, Action goBack)
  {
    _navigate = navigate;
    _goBack = goBack;
    LoadPatients();
    Console.WriteLine("Loaded patients: " + Patients.Count);
  }

  [RelayCommand]
  private void GoToPatient()
  {
    if (SelectedPatient is null)
    {
      return;
    }
    _navigate(new PatientViewModel(SelectedPatient));
  }

  private void LoadPatients()
  {
    Patients = new ObservableCollection<Patient>(_repo.GetAllPatients());


    Patients.Add(new Patient()
    {
      Id = 1,
      FirstName = "David",
      LastName = "Norell",
      Email = "david.norell@mittcloud.se",
      Phone = "009701321123",
      Status = new PatientStatus("RECEIVED"),
      SocialNumber = "123123123123",
      LastUpdated = new DateTime(),
      CreatedAt = new DateTime()
    });
    Patients.Add(new Patient()
    {
      Id = 2,
      FirstName = "Puppan",
      LastName = "Panduson",
      Email = "luring.lej@yahoo.lol",
      Phone = "112",
      SocialNumber = "8888888888888",
      Status = new PatientStatus("RECEIVED"),
      LastUpdated = new DateTime(),
      CreatedAt = new DateTime()
    });
    Patients.Add(new Patient()
    {
      Id = 3,
      FirstName = "Hans",
      LastName = "Matson",
      Email = "luxen@mail.ai",
      Phone = "112233445656",
      Status = new PatientStatus("RECEIVED"),
      SocialNumber = "89999999999999999",
      LastUpdated = new DateTime(),
      CreatedAt = new DateTime()
    });
  }

  [RelayCommand]
  private void AddPatient()
  {
  }

  [RelayCommand]
  private void UpdatePatient()
  {

  }

  [RelayCommand]
  private void DeletePatient()
  {
  }

  [RelayCommand]
  private void RefreshPatients()
  {
    LoadPatients();
    Console.WriteLine("Patient count: " + Patients.Count);
  }
}
