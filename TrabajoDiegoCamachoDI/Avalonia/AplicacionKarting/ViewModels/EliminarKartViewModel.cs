using System;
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

public partial class EliminarKartViewModel : ViewModelBase
{
    private readonly NavigationService _navigationService;
    private readonly N8NService _n8NService;

    [ObservableProperty] private AvaloniaList<Kart> _karts = new();
    [ObservableProperty] private Kart _kartSeleccionado;

    [ObservableProperty] private string _mensajeError = string.Empty;
    [ObservableProperty] private bool _tieneError;

    public EliminarKartViewModel(NavigationService navigationService, N8NService n8NService)
    {
        Titulo = "EliminarKart";
        Icono = MaterialIconKind.Delete;
        _navigationService = navigationService;
        _n8NService = n8NService;

        CargarKarts();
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
    private async Task AbrirEliminarDialog()
    {
        DialogHost.Show(new EliminarKartDialog(), "EliminarKartDialog");
    }

    [RelayCommand]
    private async Task ConfirmarEliminarKart()
    {
        if (KartSeleccionado is null) return;
        
        await _n8NService.EliminarKart(KartSeleccionado.Id);
        DialogHost.Close("EliminarKartDialog");
        KartSeleccionado = null;
        CargarKarts();
        
    }

    [RelayCommand]
    private void Cancelar()
    {
        DialogHost.Close("EliminarKartDialog");
    }

    [RelayCommand]
    private void Volver()
    {
        _navigationService.Navegar("Gestion");
    }
}