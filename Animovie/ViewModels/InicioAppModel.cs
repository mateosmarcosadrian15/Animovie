using Animovie.Services;
using System.Threading.Tasks;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Animovie.ViewModels;

public partial class InicioAppModel: ViewModelBase
{
    private NavigationService navegacionInicio;
    
    public InicioAppModel(NavigationService navegacion)
    {
        navegacionInicio = navegacion;
        
    }

    public InicioAppModel()
    {
        
    }
    
    [RelayCommand]
    public void NavegarSiluetas()
    {
        navegacionInicio.NavigateTo("siluetas");
    }
    
    [RelayCommand]
    public void NavegarVoces()
    {
        navegacionInicio.NavigateTo("voces");
    }
}