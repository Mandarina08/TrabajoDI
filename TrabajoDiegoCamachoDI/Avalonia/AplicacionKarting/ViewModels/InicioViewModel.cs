using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using AplicacionKarting.Models;
using AplicacionKarting.Services;
using AplicacionKarting.ViewModels;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;

namespace AplicacionKarting.ViewModels;

public partial class InicioViewModel : ViewModelBase
{
    [ObservableProperty] private string _fechaActualTexto = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy");
    [ObservableProperty] private int _kartsDisponibles = 0;
    [ObservableProperty] private int _totalKartsTexto = 0;
    [ObservableProperty] private int _sesionesHoyCount = 0;
    [ObservableProperty] private int _contadorSesionesActivas = 0;
    [ObservableProperty] private int _contadorPilotosActivos = 0;
    [ObservableProperty] private String _pilotosHoyTexto = "";
    [ObservableProperty] private int? _mejorVuelta = 0;
    [ObservableProperty] private string _recordVueltaTexto = "";
    [ObservableProperty] private string _recordPilotoTexto = "Carlos Sainz Jr. • Kart #07 (Outdoor)";
    [ObservableProperty] private int _mantenimientosPendientes = 0;
    [ObservableProperty] private AvaloniaList<Piloto>  _pilotos;
    [ObservableProperty] private AvaloniaList<Kart> _karts;
    [ObservableProperty] private AvaloniaList<Sesiones> _sesiones;
    [ObservableProperty] private AvaloniaList<Participaciones> _participaciones = new();
    [ObservableProperty] private AvaloniaList<Mantenimiento> _mantenimientos = new();
    private NavigationService _navigationService;
    private N8NService _n8NService;

    public InicioViewModel(NavigationService navigationService, N8NService n8NService)
    {
        Titulo = "Inicio";
        Icono = MaterialIconKind.Home;
        _navigationService = navigationService;
        _n8NService = n8NService;
        
        CargarDatos();
    }
    
    [RelayCommand]
    private async Task CargarDatos()
    {
        Pilotos = await _n8NService.ObtenerPilotos();
        foreach (var p in Pilotos)
        {
            if (p.Activo.Equals(true))
            {
                ContadorPilotosActivos++;
            }
            PilotosHoyTexto = ContadorPilotosActivos + " pilotos activos hoy";
        }
        Karts = await _n8NService.ObtenerKarts();
        foreach (var k in Karts)
        {
            if (k.Estado.Equals("Disponible"))
            {
                KartsDisponibles++;
            }
            TotalKartsTexto++;
            
        }
        Sesiones = await _n8NService.ObtenerSesiones();
        foreach (var s in Sesiones)
        {
            SesionesHoyCount++;
        }
        Participaciones = await _n8NService.ObtenerParticipaciones();
        foreach (var p in Participaciones)
        {
            if (p.MejorVueltaMs is int vuelta && (MejorVuelta > vuelta || MejorVuelta == 0))
            {
                MejorVuelta = p.MejorVueltaMs;
            }
            
        }
        RecordVueltaTexto = MejorVuelta + "ms";
        
        Mantenimientos = await _n8NService.ObtenerMantenimientos();
        foreach (var m in Mantenimientos)
        {
            MantenimientosPendientes++;
        }
    }

    [RelayCommand]
    public void Navegar(string titulo)
    {
        _navigationService.Navegar(titulo);
    }
    
    
}

public record SesionResumenItem(string Hora, string Circuito, string DuracionTexto, string Inscritos, string Estado);
public record AlertaTallerItem(string KartTitulo, string Tipo, string Descripcion);