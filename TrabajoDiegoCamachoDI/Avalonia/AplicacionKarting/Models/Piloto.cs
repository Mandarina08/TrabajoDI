using System;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AplicacionKarting.Models;

public partial class Piloto : ObservableObject
{
    public int Id { get; set; }
    
    public string Nombre { get; set; } = string.Empty;
    
    public string Apellidos { get; set; } = string.Empty;
    
    public string Apodo { get; set; }
    
    public string Telefono { get; set; } = string.Empty;
    [JsonPropertyName("fecha_nacimiento")]
    public DateTime FechaNacimiento { get; set; }
    
    public string Nivel { get; set; } = "Amateur";
    
    public bool Activo { get; set; } = true;
    
    public override string ToString()
    {
        return "Piloto: \n"  +
               "Id: " + Id +
               "\nNombre: "+ Nombre +
               "\nApellidos: " + Apellidos +
               "\nApodo: " + Apodo +
               "\nTelefono: " + Telefono +
               "\nFecha de Nacimiento: " + FechaNacimiento +
               "\nNivel: " + Nivel +
               "\nActivo: " + Activo;
        
    }
}