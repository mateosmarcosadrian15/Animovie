using System;
using System.Linq;
using System.Threading.Tasks;
using Animovie.Services;
using Animovie.Views.Dialogs;
using AppSiluetas.Services;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DialogHostAvalonia;

namespace Animovie.ViewModels;

public partial class VocesAppModel: ViewModelBase
{
    private NavigationService navegacionVoz;
    [ObservableProperty] private string contadorAciertos = String.Empty;
    [ObservableProperty] private string _text = "";
    [ObservableProperty] private string respuesta = "";
    [ObservableProperty] private string correctaPrimera = "";
    [ObservableProperty] private string correctaSegunda = "";
    [ObservableProperty] private bool _isRecord;
    [ObservableProperty] private Bitmap primeraImagen = null;
    [ObservableProperty] private Bitmap segundaImagen = null;
    [ObservableProperty] private int contador = 0;
    [ObservableProperty] private bool completadoPrimero = true;
    [ObservableProperty] private bool completadoSegundo = true;
    public VocesAppModel(NavigationService navegacion)
    {
        navegacionVoz = navegacion;
        ContadorAciertos = "Di el nombre del personaje "+Contador+"/4";
    }

    [RelayCommand]
    public void CargarImagenes()
    {
        PrimeraImagen = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/darth-vader.png")));
        SegundaImagen = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/Hulk.png")));
        CorrectaPrimera = "vader";
        CorrectaSegunda = "hulk";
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
        dialog.DataContext = this;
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
    [RelayCommand]
    public async Task Record()
    { 
        try
        {
            if (!await AppServices.MicrophonePermission.EnsurePermissionAsync())
            {
                Text = "Permiso denegado";
                return;
            }

            Text = "Preparando…";
            IsRecord = true;
            var audio = await AppServices.AudioRecorder.RecordAsync(3);

            Text = "Escuchando…";

            Text = await AppServices.SttService.TranscribeAsync(audio);
            esperandoEscucha(Text);
            IsRecord = false;
        }
        catch (Exception ex)
        {
            Text = "ERROR: " + ex.GetType().Name;
            Console.WriteLine(ex);
        }
    }

    public void Finalizado()
    {
        if (Contador == 4)
        {
            OpenDialogHost();
        }
        else
        {
            ContadorAciertos = "Di el nombre del personaje "+Contador+"/4";
        }
    }
    [RelayCommand]
    public void ReiniciarTodo()
    {
        var lifetime = Application.Current?.ApplicationLifetime;

        UserControl? view = lifetime switch
        {
            Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
                => desktop.MainWindow?.Content as UserControl,

            Avalonia.Controls.ApplicationLifetimes.ISingleViewApplicationLifetime singleView
                => singleView.MainView as UserControl,

            _ => null
        };

        if (view == null)
            return;
        Contador = 0;
        PrimeraImagen = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/darth-vader.png")));
        SegundaImagen = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/Hulk.png")));
        CorrectaPrimera = "vader";
        CorrectaSegunda = "hulk";
        CompletadoPrimero = true;
        CompletadoSegundo = true;
        ContadorAciertos = "Di el nombre del personaje "+contador+"/4";
        CloseDialogHost();
    }
    public bool Comprobar(String text,String respuesta)
    {
        String[] comprobar = text.Split(" ");
        for (int i = 0; i < comprobar.Length; i++)
        {
            if (comprobar[i].ToLower().Equals(respuesta.ToLower()))
            {
                return true;
            }
                                
        }
        return false;
    }

    public void completado(String text)
    {
        String[] comprobar = text.Split(" ");
        for (int i = 0; i < comprobar.Length; i++)
        {
            if (comprobar[i].ToLower().Equals("luffy"))
            {
                CompletadoPrimero = false;
            }
            else if(comprobar[i].ToLower().Equals("esponja"))
            {
                CompletadoSegundo = false;
            }    
        }
        
    }

        public void esperandoEscucha(String text)
        {
            if (text is null)
            {
                
            }
            else
            {
                bool aciertoP =  Comprobar(text, CorrectaPrimera);
                bool aciertoS = Comprobar(text, CorrectaSegunda);
                        if (aciertoP)
                        {
                            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/acierto.mp3");
                            Contador++;
                            Finalizado();
                            completado(Text);
                            CargarSiguiente("primera");

                        }else if (aciertoS)
                        {
                            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/acierto.mp3");
                            Contador++;
                            Finalizado();
                            completado(Text);
                            CargarSiguiente("segunda");
                        }
                        else
                        {
                            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/error.mp3");
                        }
                
            }
        }

        public void CargarSiguiente(String posicion)
        {
            if (Contador < 4)
            {
                if (posicion == "primera")
                {
                    PrimeraImagen = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/luffy.png")));
                    CorrectaPrimera = "luffy";
                }
                else if (posicion == "segunda")
                {
                    SegundaImagen = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/bob-esponja.png")));
                    CorrectaSegunda = "esponja";
                }
            }
        }
}