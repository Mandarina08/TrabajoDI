using AplicacionKarting.Services;
using AplicacionKarting.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using AplicacionKarting.ViewModels;

namespace AplicacionKarting.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public NavigationService NavigationService { get; }= new();
    public N8NService N8NService = new();

    public MainViewModel()
    {
         NavigationService.ListaVistas.Add(new InicioViewModel(NavigationService, N8NService));
         NavigationService.ListaVistas.Add(new GestionViewModel(NavigationService, N8NService));
         NavigationService.ListaVistas.Add(new AnadirKartViewModel(NavigationService, N8NService));
         NavigationService.ListaVistas.Add(new ModificarKartViewModel(NavigationService, N8NService));
         NavigationService.ListaVistas.Add(new EliminarKartViewModel(NavigationService, N8NService));
         NavigationService.ListaVistas.Add(new BusquedaKartViewModel(NavigationService, N8NService));
        // NavigationService.ListaVistas.Add(new ConsultasViewModel(NavigationService, N8NService));
        
        NavigationService.Navegar("Inicio");
    }
}