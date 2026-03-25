using CommunityToolkit.Mvvm.ComponentModel;
using Animovie.Services;

namespace Animovie.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] 
    private NavigationService navegacion = new();
}