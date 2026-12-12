using System;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AplicacionKarting.Models;

public partial class Participaciones : ObservableObject
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("sesion_id")]
    public int SesionId { get; set; }
    [JsonPropertyName("piloto_id")]
    public int PilotoId { get; set; }
    [JsonPropertyName("kart_id")]
    public int KartId { get; set; }
    [JsonPropertyName("mejor_vuelta_ms")]
    public int? MejorVueltaMs { get; set; }
    [JsonPropertyName("vueltas_completadas")]
    public int VueltasCompletadas { get; set; }
    [JsonPropertyName("posicion_final")]
    public int? PosicionFinal { get; set; }
    [JsonPropertyName("pagado")]
    public bool Pagado { get; set; }
}