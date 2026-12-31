using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Generic;

using PatientTracker.Domain;

namespace PatientTracker.ViewModels;

public partial class MainViewModel : ViewModelBase
{
  [ObservableProperty]
  private ObservableObject _currentPage;

  private readonly Stack<ObservableObject> _backStack = new();

  public bool CanGoBack => _backStack.Count > 0;

  public MainViewModel()
  {
    CurrentPage = new PatientListViewModel(NavigateTo, GoBack);
  }

  public void NavigateTo(ObservableObject page)
  {
    _backStack.Push(CurrentPage);
    CurrentPage = page;
    OnPropertyChanged(nameof(CanGoBack));
  }

  [RelayCommand]
  public void GoBack()
  {
    if (_backStack.Count > 0)
    {
      CurrentPage = _backStack.Pop();
      OnPropertyChanged(nameof(CanGoBack));
    }
  }
}
