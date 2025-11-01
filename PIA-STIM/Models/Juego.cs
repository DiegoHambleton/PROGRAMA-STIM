using System.Collections.Generic;

namespace PIA_STIM.Models
{
    public class Juego
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string ImagenUrl { get; set; }
        public decimal Precio { get; set; }
        public string Genero { get; set; }
        public DateTime FechaEstreno { get; set; }
        public string Requerimientos { get; set; }
        public List<string> Resenas { get; set; } = new List<string>();
        public string Desarrollador { get; set; }
    }
}