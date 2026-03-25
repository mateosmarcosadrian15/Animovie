using System;
using System.Threading.Tasks;
using Animovie.Services;
using Animovie.Views.Dialogs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DialogHostAvalonia;

namespace Animovie.ViewModels;

public partial class VocesAppModel: ViewModelBase
{
    private NavigationService navegacionVoz;
    [ObservableProperty] private string contadorAciertos = String.Empty;

    public VocesAppModel(NavigationService navegacion)
    {
        navegacionVoz = navegacion;
        ContadorAciertos = "0/4";
    }

    public VocesAppModel()
    {
        
    }
    
    // Metodo para poder cambiar de vista
    [RelayCommand]
    public void NavegarInicio()
    {
        navegacionVoz.NavigateTo("inicio");
    }
    
    [RelayCommand]
    public void OpenDialogHost()
    {
        FinalizarJuego dialog = new FinalizarJuego();
        dialog.DataContext = new VocesAppModel();
        DialogHost.Show(dialog,"final2");
    }
    
    [RelayCommand]
    public void CloseDialogHost()
    {
        DialogHost.Close("final2");
        
    }
    
    [RelayCommand]
    public async Task VolverInicio()
    {
        // 1. Cerramos el diálogo
        DialogHost.Close("final2");

        // 2. Esperamos un pequeño margen para que Android procese el cierre
        // 100ms suelen ser suficientes para evitar el choque de hilos
        await Task.Delay(100);

        // 3. Ejecutamos la navegación en el hilo de UI
        Avalonia.Threading.Dispatcher.UIThread.Post(() => 
        {
            try 
            {
                navegacionVoz.NavigateTo("inicio");
            }
            catch (Exception ex)
            {
                // Esto te ayudará a ver si el error persiste en la navegación
                System.Diagnostics.Debug.WriteLine($"Error al navegar: {ex.Message}");
            }
        });
    }
    
}