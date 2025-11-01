using System.Text.Json;

public static class UsuarioService
{
    private static string ruta = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "usuarios.json");

    public static List<Usuario> ObtenerUsuarios()
    {
        if (!System.IO.File.Exists(ruta)) return new List<Usuario>();

        var json = System.IO.File.ReadAllText(ruta);
        return JsonSerializer.Deserialize<List<Usuario>>(json) ?? new List<Usuario>();
    }
}
