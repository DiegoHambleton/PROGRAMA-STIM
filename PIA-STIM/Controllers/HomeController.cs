using Microsoft.AspNetCore.Mvc;
using PIA_STIM.Services;

namespace PIA_STIM.Controllers
{
    public class HomeController : Controller
    {
        private readonly IJuegoService _juegoService;

        public HomeController(IJuegoService juegoService)
        {
            _juegoService = juegoService;
        }

        public IActionResult Index()
        {
            var juegos = _juegoService.ObtenerTodosLosJuegos();
            return View(juegos);
        }

        public IActionResult Juego(int id)
        {
            var juego = _juegoService.ObtenerJuegoPorId(id);
            if (juego == null)
            {
                return NotFound();
            }
            return View(juego);
        }

        public IActionResult Library() => View();
        public IActionResult Profile() => View();
        public IActionResult Cart() => View();
        public IActionResult Login() => View();
    }
}