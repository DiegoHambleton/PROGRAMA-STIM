using PIA_STIM.Models;

namespace PIA_STIM.Services
{
    public interface IJuegoService
    {
        Juego ObtenerJuegoPorId(int id);
        List<Juego> ObtenerTodosLosJuegos();
    }
}