using System.Text.Json.Serialization;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AplicacionKarting.Models;

public partial class Kart : ObservableObject
{
    public int Id { get; set; }
    [JsonPropertyName("numero_dorsal")]
    public int NumeroDorsal { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public string Categoria { get; set; } = "Adulto";
    [JsonPropertyName("horas_uso")]
    public decimal HorasUso { get; set; }
    public string Estado { get; set; } = "Disponible";
    
    [JsonIgnore]
    [ObservableProperty]
    private Bitmap? _imagen;
    
    public override string ToString()
    {
        return "Kart: \n" +
               "Id: " + Id +
               "\n Numero Dorsal: " + NumeroDorsal +
               "\nModelo: " + Modelo +
               "\nCategoria: " + Categoria +
               "\nHoras de uso: " + HorasUso +
               "\nEstado: " + Estado;

    }
}