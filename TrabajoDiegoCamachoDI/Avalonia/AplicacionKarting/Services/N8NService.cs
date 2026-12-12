using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using AplicacionKarting.Models;
using Avalonia.Collections;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;

namespace AplicacionKarting.Services;

public class N8NService
{
    private HttpClient cliente = new();
    private string url = "http://192.168.29.12:11072/webhook";
    
    public async Task<AvaloniaList<Piloto>> ObtenerPilotos()
    {
        HttpClient client = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Piloto>>(url + "/pilotos");
    }
    public async Task<AvaloniaList<Kart>> ObtenerKarts()
    {
        HttpClient client = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Kart>>(url + "/karts");
    }
    public async Task<AvaloniaList<Sesiones>> ObtenerSesiones()
    {
        HttpClient client = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Sesiones>>(url + "/sesiones");
    }
    public async Task<AvaloniaList<Participaciones>> ObtenerParticipaciones()
    {
        HttpClient client = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Participaciones>>(url + "/participaciones");
    }
    public async Task<AvaloniaList<Mantenimiento>> ObtenerMantenimientos()
    {
        HttpClient client = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Mantenimiento>>(url + "/mantenimientos");
    }
    public async Task<int> EnviarKart(Kart kart)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url + "/anadirKart", kart);
        respuesta.EnsureSuccessStatusCode();
        var json = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        int idKart = json.GetProperty("id").GetInt32();
        return idKart;
    }
    public async Task EnviarImagenes(IStorageFile imagen, int uidproducto)
    {
        using HttpClient client = new();
        using var contenido = new MultipartFormDataContent();
        await using var stream = await imagen.OpenReadAsync();
        var archivo = new StreamContent(stream);
        archivo.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        contenido.Add(archivo, "imagen", imagen.Name);
        await cliente.PostAsync(url+"/imagenesKart/?uidproducto="+uidproducto, contenido);
    }
    public async Task EditarKart(Kart kart)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url + "/editarKart", kart);
        respuesta.EnsureSuccessStatusCode();
    }

    public async Task EliminarKart(int id)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url + "/eliminarKart/",  id );
        respuesta.EnsureSuccessStatusCode();
    }
    
    public async Task<Bitmap?> ObtenerImagenKart(int idKart)
    {
        try
        {
            using HttpClient cliente = new();
            var respuesta = await cliente.GetAsync($"{url}/obtenerImagenKart?idKart={idKart}");

            if (!respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            using var stream = await respuesta.Content.ReadAsStreamAsync();
            return new Bitmap(stream);
        }
        catch
        {
            return null;
        }
    }
    
}