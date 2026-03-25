using System;
using Animovie.Services;
using Animovie.Views.Dialogs;
using AppSiluetas.Services;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DialogHostAvalonia;

namespace Animovie.ViewModels;

public partial class SiluetasAppModel: ViewModelBase
{
    private NavigationService navegacionSilueta;
    [ObservableProperty] private string contadorAciertos = String.Empty;
    
    [ObservableProperty] private bool isLevelOk;
    private bool okV, okG, okL, okR, okC;
    
    public SiluetasAppModel(NavigationService navegacion)
    {
        navegacionSilueta = navegacion;
        ContadorAciertos = "0/6";

    }

    public SiluetasAppModel()
    {
        
    }
    
    // Metodo para poder cambiar de vista
    [RelayCommand]
    public void NavegarInicio()
    {
        navegacionSilueta.NavigateTo("inicio");
    }
    
    [RelayCommand]
    public void Tap(string letra)
    {
        if (IsLevelOk)
        {
            return;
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
    
    [RelayCommand]
    private void DragCompleted(VectorEventArgs e)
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

        string letra = thumb.Name;

        var window = TopLevel.GetTopLevel(thumb);
        var borderPos = thumb.TranslatePoint(new Point(0, 0), window);
        if (borderPos is not Point bp)
            return;
        var borderRect = new Rect(bp, thumb.Bounds.Size);
        var view = thumb.FindAncestorOfType<UserControl>();

        if (letra != null)
        {
            var dropZone = view.FindControl<Border>("Silueta"+letra);

            var zonePos = dropZone.TranslatePoint(new Point(0, 0), window);
            if (zonePos is not Point zp)
                return;

            var zoneRect = new Rect(zp, dropZone.Bounds.Size);

            bool entro = borderRect.Intersects(zoneRect);

            if (entro)
            {
                Console.WriteLine("OK");
            }
            else
            {
                Console.WriteLine("NO OK");
            
            }

        
            bool entroEnAlgunaZona = false;

            string[] letras = { "C", "L", "P", "V", "G" };

            foreach (var l in letras)
            {
                var zona = view.FindControl<Border>("Silueta"+l);
                var pos = zona.TranslatePoint(new Point(0, 0), window);
                if (pos is not Point p)
                    continue;

                var rect = new Rect(p, zona.Bounds.Size);

                if (borderRect.Intersects(rect))
                {
                    entroEnAlgunaZona = true;
                    break;
                }
            }
        

            switch (letra)
            {
                case "C":
                    okC = entro;
                    break;
                case "L":
                    okL = entro;
                    break;
                case "P":
                    okR = entro;
                    break;
                case "V":
                    okV = entro;
                    break;
                case "G":
                    okG = entro;
                    break;
            }

            IsLevelOk = okC && okL && okR && okV && okG;


            if (entro)
            {
                
                if (letra == "L")
                    AppServices.AudioPlayer.PlayFromAsset("avares://AppSiluetas/Assets/leon.mp3");
                else if (letra == "C")
                    AppServices.AudioPlayer.PlayFromAsset("avares://AppSiluetas/Assets/cerdo.mp3");
                else if (letra == "P")
                    AppServices.AudioPlayer.PlayFromAsset("avares://AppSiluetas/Assets/perro.mp3");
                else if (letra == "V")
                    AppServices.AudioPlayer.PlayFromAsset("avares://AppSiluetas/Assets/vaca.mp3");
                else if (letra == "G")
                    AppServices.AudioPlayer.PlayFromAsset("avares://AppSiluetas/Assets/gato.mp3");
            }else if (entroEnAlgunaZona)
            {
                AppServices.AudioPlayer.PlayFromAsset("avares://AppSiluetas/Assets/errorColocar.mp3");
            }
        }
    }
    
    [RelayCommand]
    public void OpenDialogHost()
    {
        FinalizarSiluetas dialog = new FinalizarSiluetas();
        dialog.DataContext = new VocesAppModel();
        DialogHost.Show(dialog,"final1");
    }
    
    [RelayCommand]
    public void CloseDialogHost()
    {
        DialogHost.Close("final1");
        
    }
    
}