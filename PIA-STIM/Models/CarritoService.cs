using System.Text.Json;
using PIA_STIM.Models;

public class CarritoService
{
    private readonly string rutaArchivo = "carrito.json";

    public List<Producto> ObtenerCarrito()
    {
        if (!System.IO.File.Exists(rutaArchivo))
            return new List<Producto>();

        var json = System.IO.File.ReadAllText(rutaArchivo);
        return JsonSerializer.Deserialize<List<Producto>>(json);
    }

    public void GuardarCarrito(List<Producto> productos)
    {
        var json = JsonSerializer.Serialize(productos);
        System.IO.File.WriteAllText(rutaArchivo, json);
    }

    public void EliminarProducto(int id)
    {
        var carrito = ObtenerCarrito();
        var producto = carrito.FirstOrDefault(p => p.Id == id);
        if (producto != null)
        {
            carrito.Remove(producto);
            GuardarCarrito(carrito);
        }
    }
}
