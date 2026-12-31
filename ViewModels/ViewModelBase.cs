using CommunityToolkit.Mvvm.ComponentModel;
using PatientTracker.Data;

namespace PatientTracker.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
  static private protected readonly PatientRepository _repo = new();
}
