using System;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AplicacionKarting.Models;

public partial class Mantenimiento : ObservableObject
{
    public int Id { get; set; }
    [JsonPropertyName("kart_id")]
    public int KartId { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string Tipo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Coste { get; set; }
    public bool Resuelto { get; set; }
    
}