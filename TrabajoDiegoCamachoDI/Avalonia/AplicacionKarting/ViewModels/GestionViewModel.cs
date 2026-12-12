using AplicacionKarting.Services;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;

namespace AplicacionKarting.ViewModels;

public partial class GestionViewModel : ViewModelBase
{
    private NavigationService _navigationService;
    private N8NService _n8NService;
    
    public GestionViewModel(NavigationService navigationService, N8NService n8NService)
    {
        Titulo = "Gestion";
        Icono = MaterialIconKind.Settings;
        _navigationService = navigationService;
        _n8NService = n8NService;
    }  
    [RelayCommand]
    public void Navegar(string titulo)
    {
        _navigationService.Navegar(titulo);
    }
}
