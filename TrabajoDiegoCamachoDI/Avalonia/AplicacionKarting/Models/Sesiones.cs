using System;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AplicacionKarting.Models;

public partial class Sesiones : ObservableObject
{
    public int Id { get; set; }
    [JsonPropertyName("fecha_hora")]
    public DateTime FechaHora { get; set; }
    public string Circuito { get; set; } = "Outdoor";
    [JsonPropertyName("duracion_minutos")]
    public int DuracionMinutos { get; set; } = 10;
    [JsonPropertyName("precio_por_piloto")]
    public decimal PrecioPorPiloto { get; set; } = 15.00m;
    public string Estado { get; set; } = "Programada";
    [JsonPropertyName("capacidad_maxima")]
    public int CapacidadMaxima { get; set; } = 10;
    
    
    
}