using System.Collections.ObjectModel;
using Animovie.ViewModels;
using Animovie.Views;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using FluentAvalonia.UI.Controls;

namespace Animovie.Services;

public partial class NavigationService:ObservableObject
{
    [ObservableProperty] 
    private ObservableCollection<NavigationViewItem> menuItems = new();
    
    [ObservableProperty] 
    private ContentControl vistaActual;
    
    [ObservableProperty]
    private NavigationViewItem menuSeleccionado;

    private NavigationViewItem itemInicio, itemSilueta, itemVoz;
    private NavigationViewItem itemService;

    [ObservableProperty] private bool verNavegacion = false;

    public NavigationService()
    {
        itemInicio = new NavigationViewItem()
        {
            Content = "Inicio",
            Tag = "inicio",
            IconSource = new SymbolIconSource(){Symbol = Symbol.Home}
        };
        
        
        
        MenuItems.Add(itemInicio);
        //MenuItems.Add(itemSilueta);
        //MenuItems.Add(itemVoz);
        
        NavigateTo("inicio");
    }

    public void NavigateTo(string tag)
    {
        if (tag.Equals("inicio"))
        {
            InicioApp inicio = new InicioApp();
            inicio.DataContext = new InicioAppModel(this);
            VistaActual = inicio;
            MenuSeleccionado = itemInicio;
            VerNavegacion = false;
        }
        else if (tag.Equals("siluetas"))
        {
            Siluetas silueta = new Siluetas();
            silueta.DataContext = new SiluetasAppModel(this);
            VistaActual = silueta;
            MenuSeleccionado = itemInicio;
            VerNavegacion = false;
        }
        else if (tag.Equals("voces"))
        {
            Voces voces = new Voces();
            voces.DataContext = new VocesAppModel(this);
            VistaActual = voces;
            MenuSeleccionado = itemInicio;
            VerNavegacion = false;
        }
        
    }
    
    partial void OnMenuSeleccionadoChanged(NavigationViewItem item)
    {
        NavigateTo(item.Tag.ToString());
    }
    
    
}