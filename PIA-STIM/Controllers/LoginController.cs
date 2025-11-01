using Microsoft.AspNetCore.Mvc;
using PIA_STIM.Models;

public class LoginController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View(); // Esto carga Views/Login/Login.cshtml
    }

    [HttpPost]
    public IActionResult Login(string nombre, string contraseña)
    {
        var usuarios = UsuarioService.ObtenerUsuarios();
        var usuario = usuarios.FirstOrDefault(u => u.Nombre == nombre && u.Contraseña == contraseña);

        if (usuario != null)
        {
            ViewBag.Mensaje = $"¡Bienvenido, {usuario.Nombre}!";
            ViewBag.Tipo = "success";
            /*return View();*/ // Se queda en Login.cshtml
        }
        ViewBag.Mensaje = "Usuario no existe o contraseña incorrecta";
        ViewBag.Tipo = "error";
        return View(); // También se queda en Login.cshtml
    }
}

