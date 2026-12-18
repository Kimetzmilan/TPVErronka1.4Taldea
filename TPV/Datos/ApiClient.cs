using System.Net.Http.Json;
using System.Text.Json;
using TPV.Modelos;

namespace TPV.Datos;

public record ResultadoLogin(Usuario Usuario, string Error);

public record ResultadoMesas(List<Mesa> Mesas, string Error);

public static class ApiClient
{
    private record UsuarioApi(int Id, string Izena, string Rol);
    private record MesaApi(int Id, int Kapazitate_max, string Egoera);
    private record RespuestaApi(string Message, string Detail, UsuarioApi Data, List<MesaApi> DataList);

    private static readonly string UrlBase =
        (Environment.GetEnvironmentVariable("TPV_API_URL") ?? "http://192.168.2.2:5000") + "/api/";

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(8) };

    public static async Task<ResultadoLogin> LoginAsync(string contraseña) {

        if (string.IsNullOrEmpty(contraseña) || !System.Text.RegularExpressions.Regex.IsMatch(contraseña, @"^\d{5,9}$"))
            return new ResultadoLogin(null, "Pasahitza ID-a eta 4 zenbaki izan behar da.");

        var cuerpo = new Dictionary<string, string> { ["Pasahitza"] = contraseña };

        var (datos, error) = await LlamarAsync(() => Http.PostAsJsonAsync(UrlBase + "erabiltzailea/", cuerpo));
        if (error != null) return new ResultadoLogin(null, error);
        if (datos.Data == null) return new ResultadoLogin(null, "Erantzuna hutsik dago.");

        return new ResultadoLogin(new Usuario(datos.Data.Id, datos.Data.Izena, datos.Data.Rol), null);
    }

    public static async Task<ResultadoMesas> MesasAsync()
    {
        var (datos, error) = await LlamarAsync(() => Http.GetAsync(UrlBase + "erabiltzailea/"));
        if (error != null) return new ResultadoMesas(null, error);

        var mesas = (datos.DataList ?? new()).Select(m => new Mesa(m.Id, m.Kapazitate_max, EstadoDe(m.Egoera))).ToList();
        return new ResultadoMesas(mesas, null);
    }

    private static EstadoMesa EstadoDe(string egoera) => egoera?.ToLowerInvariant() switch
    {
        "okupatuta" => EstadoMesa.Ocupada,
        "erreserbatuta" => EstadoMesa.Reservada,
        _ => EstadoMesa.Libre
    };

    private static async Task<(RespuestaApi Datos, string Error)> LlamarAsync(Func<Task<HttpResponseMessage>> peticion)
    {
        try
        {
            using var respuesta = await peticion();

            var texto = await respuesta.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine(
                $"{respuesta.RequestMessage?.Method} {respuesta.RequestMessage?.RequestUri} -> {(int)respuesta.StatusCode} {texto}");

            var datos = await LeerAsync(respuesta);
            return respuesta.IsSuccessStatusCode && datos != null
                ? (datos, null)
                : (null, Mensaje(datos, (int)respuesta.StatusCode));
        }
        catch (TaskCanceledException)
        {
            return (null, "La API no responde (tiempo de espera agotado).");
        }
        catch (HttpRequestException ex) 
        {
            return (null, "No se pudo conectar con la API: " + ex.Message);
        }
    }

    private static async Task<RespuestaApi> LeerAsync(HttpResponseMessage respuesta)
    {
        try { return await respuesta.Content.ReadFromJsonAsync<RespuestaApi>(); }
        catch (JsonException) { return null; }
    }

    private static string Mensaje(RespuestaApi datos, int codigo)
    {
        if (codigo == 401 || codigo == 404) return "Pasahitza okerra";
        if (string.IsNullOrWhiteSpace(datos?.Message)) return $"Error {codigo}";
        return string.IsNullOrWhiteSpace(datos.Detail) ? datos.Message : $"{datos.Detail}";
    }
}
