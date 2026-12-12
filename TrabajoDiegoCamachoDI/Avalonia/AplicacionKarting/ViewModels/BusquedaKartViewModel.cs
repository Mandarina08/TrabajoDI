using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using AplicacionKarting.Models;
using AplicacionKarting.Services;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;

namespace AplicacionKarting.ViewModels;

public partial class BusquedaKartViewModel : ViewModelBase
{
    private readonly NavigationService _navigationService;
    private readonly N8NService _n8NService;

    
    [ObservableProperty] private AvaloniaList<Kart> _karts = new();
    [ObservableProperty] private AvaloniaList<Kart> _kartsFiltrados = new();
    [ObservableProperty] private string _filtroDorsal = string.Empty;
    [ObservableProperty] private string _filtroModelo = string.Empty;
    [ObservableProperty] private string _estadoSeleccionado = "Todos";
    [ObservableProperty] private string _contadorResultados = "Mostrando 0 karts";
    [ObservableProperty] private bool _sinResultados;

    public ObservableCollection<string> EstadosFiltro { get; } = new()
    {
        "Todos",
        "Disponible",
        "En Pista",
        "En Taller",
        "Baja"
    };

    public BusquedaKartViewModel(NavigationService navigationService, N8NService n8NService)
    {
        Titulo = "BusquedaKart";
        Icono = MaterialIconKind.Magnify;
        _navigationService = navigationService;
        _n8NService = n8NService;

        CargarKarts();
    }

    partial void OnFiltroDorsalChanged(string dorsal)
    {
        AplicarFiltros();
    }

    partial void OnFiltroModeloChanged(string modelo)
    { 
        AplicarFiltros();
    }

    partial void OnEstadoSeleccionadoChanged(string estado)
    {
        AplicarFiltros();
    } 

    [RelayCommand]
    private async Task CargarKarts()
    {
        Karts = await _n8NService.ObtenerKarts();
        foreach (var k in Karts)
        {
            k.Imagen = await _n8NService.ObtenerImagenKart(k.Id);
        }
        AplicarFiltros();
    }

    private void AplicarFiltros()
{
    AvaloniaList<Kart> listaTemporal = new AvaloniaList<Kart>();
    
    foreach (Kart kart in Karts)
    {
        bool cumpleDorsal = true;
        bool cumpleModelo = true;
        bool cumpleEstado = true;
        
        if (!string.IsNullOrWhiteSpace(FiltroDorsal))
        {
            string textoBuscado = FiltroDorsal.Replace("#", "");
            string dorsalKart = kart.NumeroDorsal.ToString();

            if (!dorsalKart.Contains(textoBuscado))
            {
                cumpleDorsal = false;
            }
        }
        if (!string.IsNullOrWhiteSpace(FiltroModelo))
        {
            string modeloBuscado = FiltroModelo.ToLower();
            string modeloKart = "";

            if (kart.Modelo != null)
            {
                modeloKart = kart.Modelo.ToLower();
            }

            if (!modeloKart.Contains(modeloBuscado))
            {
                cumpleModelo = false;
            }
        }
        if (!string.IsNullOrWhiteSpace(EstadoSeleccionado) && EstadoSeleccionado != "Todos")
        {
            if (kart.Estado != EstadoSeleccionado)
            {
                cumpleEstado = false;
            }
        }
        if (cumpleDorsal && cumpleModelo && cumpleEstado)
        {
            listaTemporal.Add(kart);
        }
    }
    KartsFiltrados = new AvaloniaList<Kart>(listaTemporal);
    if (listaTemporal.Count == 0)
    {
        SinResultados = true;
    }
    else
    {
        SinResultados = false;
    }
    if (listaTemporal.Count == 1)
    {
        ContadorResultados = "Mostrando 1 kart";
    }
    else
    {
        ContadorResultados = "Mostrando " + listaTemporal.Count + " karts";
    }
}

    [RelayCommand]
    private void LimpiarFiltros()
    {
        FiltroDorsal = string.Empty;
        FiltroModelo = string.Empty;
        EstadoSeleccionado = "Todos";
    }

    [RelayCommand]
    private void Volver()
    {
        _navigationService.Navegar("Gestion");
    }
}