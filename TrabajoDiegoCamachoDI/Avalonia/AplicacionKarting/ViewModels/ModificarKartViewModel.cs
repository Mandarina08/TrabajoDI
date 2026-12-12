using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using AplicacionKarting.Models;
using AplicacionKarting.Services;
using AplicacionKarting.Views.Dialogs;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DialogHostAvalonia;
using Material.Icons;

namespace AplicacionKarting.ViewModels;

public partial class ModificarKartViewModel : ViewModelBase
{
    private readonly NavigationService _navigationService;
    private readonly N8NService _n8NService;

    [ObservableProperty] private AvaloniaList<Kart> _karts = new();
    [ObservableProperty] private Kart _kartSeleccionado;
    public ObservableCollection<string> Categorias { get; } = new()
    {
        "Junior",
        "Adulto",
        "Biplaza"
    };

    public ObservableCollection<string> Estados { get; } = new()
    {
        "Disponible",
        "En Pista",
        "En Taller",
        "Baja"
    };

    public ModificarKartViewModel(NavigationService navigationService, N8NService n8NService)
    {
        Titulo = "Modificar";
        Icono = MaterialIconKind.Pencil;
        _navigationService = navigationService;
        _n8NService = n8NService;

        CargarKarts();
    }
    
    [RelayCommand]
    public void AbrirKartDialog()
    {
        DialogHost.Show(new KartDialog(), "KartDialog");
    }

    [RelayCommand]
    public void CerrarDialog()
    {
        DialogHost.Close("KartDialog");
    }
    [RelayCommand]
    private async Task CargarKarts()
    {
            Karts = await _n8NService.ObtenerKarts();
            foreach (var k in Karts)
            {
                k.Imagen = await _n8NService.ObtenerImagenKart(k.Id);
            }
    }

    [RelayCommand]
    private void Volver()
    {
        _navigationService.Navegar("Gestion");
    }

    [RelayCommand]
    private async Task EditarKart()
    {
        await _n8NService.EditarKart(KartSeleccionado);
        CargarKarts();
        CerrarDialog();
    }

   
}