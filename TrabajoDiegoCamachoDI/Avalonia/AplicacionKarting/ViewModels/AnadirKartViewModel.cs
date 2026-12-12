using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using AplicacionKarting.Models;
using AplicacionKarting.Services;
using Avalonia.Collections;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;

namespace AplicacionKarting.ViewModels;

public partial class AnadirKartViewModel : ViewModelBase
{
    private readonly NavigationService _navigationService;
    private readonly N8NService _n8NService;

    [ObservableProperty] private int _numeroDorsal = 1;
    [ObservableProperty] private string _modelo = string.Empty;
    [ObservableProperty] private string _categoriaSeleccionada = "Adulto";
    [ObservableProperty] private decimal _horasUso = 0.00m;
    [ObservableProperty] private string _estadoSeleccionado = "Disponible";
    [ObservableProperty] private AvaloniaList<Kart> _karts = new();
    [ObservableProperty] private AvaloniaList<int> _dorsales = new();
    private FilePickerService _filePickerService = new();
    private IStorageFile _imagenPicker;
    [ObservableProperty] private bool _mostrarImagen;
    [ObservableProperty] private Bitmap? _imagen;

    [ObservableProperty] private string _mensajeEstado = string.Empty;
    [ObservableProperty] private string _colorMensaje = "#22C55E";
    [ObservableProperty] private bool _tieneMensaje;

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

    public AnadirKartViewModel(NavigationService navigationService, N8NService n8NService)
    {
        Titulo = "Anadir";
        Icono = MaterialIconKind.GoKart;
        _navigationService = navigationService;
        _n8NService = n8NService;
    }

    [RelayCommand]
    private async void GuardarKart()
    {
        Karts = await _n8NService.ObtenerKarts();
        foreach (var k in Karts)
        {
            Dorsales.Add(k.NumeroDorsal);
        }
        if (NumeroDorsal <= 0)
        {
            MostrarMensaje("El número de dorsal debe ser mayor que 0.", esError: true);
            return;
        }
        if (Dorsales.Contains(NumeroDorsal))
        {
            string listaDorsales = string.Join(", ", Dorsales);
            MostrarMensaje($"El número de dorsal debe de ser distinto a los ya existentes estos son: {listaDorsales} ", esError: true);
            return;
        }

        if (string.IsNullOrWhiteSpace(Modelo))
        {
            MostrarMensaje("Debes indicar el modelo del kart.", esError: true);
            return;
        }
        var kart = new Kart
        {
            NumeroDorsal = NumeroDorsal,
            Modelo = Modelo,
            Categoria = CategoriaSeleccionada,
            HorasUso = HorasUso,
            Estado = EstadoSeleccionado
        };

        int id = await _n8NService.EnviarKart(kart);
        MostrarMensaje("Kart creado correctamente con ID:" +  id, esError: false);
        await _n8NService.EnviarImagenes(_imagenPicker, id);
        LimpiarCampos();
    }

    [RelayCommand]
    private void Limpiar()
    {
        LimpiarCampos();
        TieneMensaje = false;
    }
    [RelayCommand]
    public async Task SeleccionarImagen()
    {
        _imagenPicker = await _filePickerService.SeleccionaImagen();
        if (_imagenPicker == null)
        {
            return;
        }

        MostrarImagen = true;
        await using var stream = await _imagenPicker.OpenReadAsync();
        Imagen = new Bitmap(stream);
    }
    [RelayCommand]
    private void Volver()
    {
        _navigationService.Navegar("Gestion");
    }

    private void LimpiarCampos()
    {
        NumeroDorsal = 1;
        Modelo = string.Empty;
        CategoriaSeleccionada = "Adulto";
        HorasUso = 0.00m;
        EstadoSeleccionado = "Disponible";
    }

    private void MostrarMensaje(string texto, bool esError)
    {
        MensajeEstado = texto;
        ColorMensaje = esError ? "#EF4444" : "#22C55E";
        TieneMensaje = true;
    }
}