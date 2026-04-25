using System;
using System.Linq;
using Animovie.Services;
using Animovie.Views.Dialogs;
using AppSiluetas.Services;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DialogHostAvalonia;

namespace Animovie.ViewModels;

public partial class SiluetasAppModel : ViewModelBase
{
    private NavigationService navegacionSilueta;
    [ObservableProperty] private string contadorAciertos = "Coloca las imagenes en su categoria 0/6";
    private static int contadorAciertosCajaB = 0;
    private static int contadorAciertosCajaA = 0;
    [ObservableProperty] private bool isLevelOk = false;
    [ObservableProperty] private Bitmap spiderman = null;
    [ObservableProperty] private Bitmap starwars = null;
    [ObservableProperty] private Bitmap backtothefuture = null;
    [ObservableProperty] private Bitmap toystory = null;
    [ObservableProperty] private Bitmap  cars= null;
    [ObservableProperty] private Bitmap marvel = null;
    private bool swColocado;
    private bool spColocado;
    private bool cColocado;
    private bool bfColocado;
    private bool tsColocado;
    private bool mColocado;


    public SiluetasAppModel(NavigationService navegacion)
    {
        navegacionSilueta = navegacion;
    }

    public SiluetasAppModel()
    {
    }
    [RelayCommand]
    public void CargarImagenes()
    {
        Spiderman = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/spiderman.png")));
        Starwars = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/Star_Wars.png")));
        Backtothefuture = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/regreso_futuro.png")));
        Toystory = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/toy_story.png")));
        Cars = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/cars.png")));
        Marvel = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/marvel.png")));
    }

    // Metodo para poder cambiar de vista
    [RelayCommand]
    public void NavegarInicio()
    {
        contadorAciertosCajaA = 0;
        contadorAciertosCajaB = 0;
        navegacionSilueta.NavigateTo("inicio");
    }

    [RelayCommand]
    public void Tap(string letra)
    {
        if (letra.Contains("SW"))
        {
            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/starwars.mp3");
        }
        else if (letra.Contains("SP"))
        {
            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/spiderman.mp3");
        }
        else if (letra.Contains("BF"))
        {
            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/backtothefuture.mp3");
        }
        else if (letra.Contains("C"))
        {
            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/cars.mp3");
        }
        else if (letra.Contains("TS"))
        {
            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/toystory.mp3");
        }else if (letra.Contains("M"))
        {
            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/marvel.mp3");
        }
    }
    
    [RelayCommand]
    private void DragCompleted(VectorEventArgs e)
    {
        if (e.Source is not Thumb thumb)
            return;

        var view = thumb.FindAncestorOfType<UserControl>();
        var window = TopLevel.GetTopLevel(thumb);

        if (view == null || window == null)
            return;

        var thumbPos = thumb.TranslatePoint(new Point(0, 0), window);
        if (thumbPos == null)
            return;

        var thumbRect = new Rect(thumbPos.Value, thumb.Bounds.Size);

        bool estaDentroCaja = false;
        bool correctoEnCaja = false;
        string? cajaActual = null;

        string[] cajas = { "CajaA", "CajaB" };

        foreach (var cajaNombre in cajas)
        {
            var caja = view.FindControl<Border>(cajaNombre);
            if (caja == null)
                continue;

            var cajaPos = caja.TranslatePoint(new Point(0, 0), window);
            if (cajaPos == null)
                continue;

            var cajaRect = new Rect(cajaPos.Value, caja.Bounds.Size);

            if (!thumbRect.Intersects(cajaRect))
                continue;

            estaDentroCaja = true;
            cajaActual = cajaNombre;
            correctoEnCaja = EsCorrecto(thumb.Name, cajaNombre);
            break;
        }

        bool yaEstabaColocado = EstaColocado(thumb.Name);
        
        if (estaDentroCaja && correctoEnCaja && !yaEstabaColocado)
        {
            SetColocado(thumb.Name, true);
            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/acierto.mp3");
            if (cajaActual == "CajaA")
                contadorAciertosCajaA++;
            else if (cajaActual == "CajaB")
                contadorAciertosCajaB++;
        }else if (estaDentroCaja && !correctoEnCaja)
        {
            AppServices.AudioPlayer.PlayFromAsset("avares://Animovie/Assets/error.mp3");

        }
        else if (!estaDentroCaja && yaEstabaColocado)
        {
            SetColocado(thumb.Name, false);

            if (thumb.Name is "C" or "TS")
                contadorAciertosCajaA--;
            else
                contadorAciertosCajaB--;
        }
        
        ContadorAciertos =
            $"Coloca las imagenes en su categoria {contadorAciertosCajaA + contadorAciertosCajaB}/6";

        
        if (contadorAciertosCajaA == 2 && contadorAciertosCajaB == 4)
        {
            IsLevelOk = true;
            OpenDialogHost();
        }
    }

    private bool EstaColocado(string thumbName)
    {
        return thumbName switch
        {
            "SW" => swColocado,
            "SP" => spColocado,
            "C" => cColocado,
            "BF" => bfColocado,
            "TS" => tsColocado,
            "M" => mColocado,
            _ => false
        };
    }

    private void SetColocado(string thumbName, bool valor)
    {
        switch (thumbName)
        {
            case "SW":
                        swColocado = valor;
                        Starwars = null; break;
            case "SP":
                        spColocado = valor;
                        Spiderman = null; break;
            case "C": cColocado = valor;
                        Cars = null;break;
            case "BF": bfColocado = valor;
                Backtothefuture = null;break;
            case "TS": tsColocado = valor;
                Toystory = null;break;
            case "M": mColocado = valor;
                Marvel = null; break;
        }
    }

    [RelayCommand]
    public void Scroll(VectorEventArgs e)
    {
        if (IsLevelOk)
        {
            return;
        }

        if (e.Source is not Thumb thumb)
            return;

        if (thumb.RenderTransform is not TranslateTransform t)
        {
            t = new TranslateTransform();
            thumb.RenderTransform = t;
        }

        t.X += e.Vector.X;
        t.Y += e.Vector.Y;
    }

    private bool EsCorrecto(string thumbName, string cajaName)
    {
        return cajaName switch
        {
            "CajaA" => thumbName is "C" or "TS",
            "CajaB" => thumbName is "SW" or "SP" or "BF" or "M",
            _ => false
        };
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

        foreach (var thumb in view.GetVisualDescendants().OfType<Thumb>())
        {
            if (thumb.RenderTransform is TranslateTransform t)
            {
                t.X = 0;
                t.Y = 0;
            }
        }

        swColocado = false;
        spColocado = false;
        cColocado = false;
        bfColocado = false;
        tsColocado = false;
        mColocado = false;
        Spiderman = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/spiderman.png")));
        Starwars = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/Star_Wars.png")));
        Backtothefuture = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/regreso_futuro.png")));
        Toystory = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/toy_story.png")));
        Cars = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/cars.png")));
        Marvel = new Bitmap(AssetLoader.Open(new Uri("avares://Animovie/Assets/marvel.png")));
        ContadorAciertos = "Coloca las imagenes en su categoria 0/6";
        contadorAciertosCajaA = 0;
        contadorAciertosCajaB = 0;
        IsLevelOk = false;

        CloseDialogHost();
    }

    [RelayCommand]
    public void OpenDialogHost()
    {
        FinalizarSiluetas dialog = new FinalizarSiluetas();
        DialogHost.Show(dialog, "final1");
    }

    [RelayCommand]
    public void CloseDialogHost()
    {
        DialogHost.Close("final1");
    }
}