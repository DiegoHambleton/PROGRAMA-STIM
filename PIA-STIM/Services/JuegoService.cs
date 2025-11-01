using PIA_STIM.Models;
using System.Collections.Generic;
using System.Linq;

namespace PIA_STIM.Services
{
    public class JuegoService : IJuegoService
    {
        private readonly List<Juego> _juegos = new()
        {
            new Juego
            {
                Id = 1,
                Titulo = "Persona 3 Reload",
                Descripcion = "Vive la experiencia del RPG clásico Persona 3, completamente renovado con gráficos modernos, jugabilidad mejorada y nuevo contenido.",
                ImagenUrl = "https://assetsio.gnwcdn.com/Persona-3-Reload_3C2u8BC.png?width=414&quality=70&format=jpg&auto=webp",
                Precio = 1299.00m,
                Genero = "RPG",
                FechaEstreno = new DateTime(2024, 2, 2),
                Requerimientos = "SO: Windows 10 | Procesador: Intel Core i5-2400 | Memoria: 6 GB RAM | Gráficos: NVIDIA GeForce GTX 650 Ti",
                Desarrollador = "Atlus",
                Resenas = new List<string>
                {
                    "Excelente remake que respeta el original - 9/10",
                    "Grata sorpresa para fans y nuevos jugadores - 9/10"
                }
            },
            new Juego
            {
                Id = 2,
                Titulo = "Persona 4 Golden",
                Descripcion = "Una aventura RPG donde un grupo de estudiantes investiga misteriosos asesinatos en un pequeño pueblo, desentrañando secretos sobrenaturales.",
                ImagenUrl = "https://assets.nintendo.com/image/upload/q_auto/f_auto/ncom/software/switch/70010000060320/c0a375d02bff3def365bd98f274fd248c3d313c5f4fdd62590fed270185a9b69",
                Precio = 499.00m,
                Genero = "RPG",
                FechaEstreno = new DateTime(2020, 6, 13),
                Requerimientos = "SO: Windows 8.1 | Procesador: Intel Core i5-650 | Memoria: 4 GB RAM | Gráficos: NVIDIA GeForce GT 730",
                Desarrollador = "Atlus",
                Resenas = new List<string>
                {
                    "Una de las mejores historias en RPGs - 10/10",
                    "Personajes memorables y jugabilidad adictiva - 9.5/10"
                }
            },
            new Juego
            {
                Id = 3,
                Titulo = "Persona 5 Royal",
                Descripcion = "Vive la experiencia definitiva de Persona 5 con contenido adicional, nuevos personajes y una historia expandida en este aclamado RPG.",
                ImagenUrl = "https://assets.nintendo.com/image/upload/c_fill,w_1200/q_auto:best/f_auto/dpr_2.0/ncom/software/switch/70010000043147/684bd8b00abcbf6dd122727a27c01a337f667bef825f4f4662efad9854b72fd4",
                Precio = 1199.00m,
                Genero = "RPG",
                FechaEstreno = new DateTime(2022, 10, 21),
                Requerimientos = "SO: Windows 10 | Procesador: Intel Core i7-4790 | Memoria: 8 GB RAM | Gráficos: NVIDIA GeForce GTX 760",
                Desarrollador = "Atlus",
                Resenas = new List<string>
                {
                    "Obra maestra absoluta - 10/10",
                    "El estilo y la jugabilidad son increíbles - 9.8/10"
                }
            },
            new Juego
            {
                Id = 4,
                Titulo = "Hades",
                Descripcion = "Desafía al dios de los muertos mientras luchas para escapar del Inframundo en este roguelike de acción de los creadores de Bastion.",
                ImagenUrl = "/hades.jpg",
                Precio = 399.00m,
                Genero = "Roguelike/Action",
                FechaEstreno = new DateTime(2020, 9, 17),
                Requerimientos = "SO: Windows 7 SP1 | Procesador: Dual Core 2.4 GHz | Memoria: 4 GB RAM | Gráficos: 1GB VRAM",
                Desarrollador = "Supergiant Games",
                Resenas = new List<string>
                {
                    "Adictivo y con gran estilo artístico - 10/10",
                    "La mejor combinación de narrativa y acción - 9.8/10"
                }
            },
            new Juego
            {
                Id = 5,
                Titulo = "Stardew Valley",
                Descripcion = "Hereda la vieja granja de tu abuelo y conviértete en un experto agricultor en este RPG de vida en el campo lleno de encanto.",
                ImagenUrl = "/stardew_valley.png",
                Precio = 249.00m,
                Genero = "Simulación/RPG",
                FechaEstreno = new DateTime(2016, 2, 26),
                Requerimientos = "SO: Windows Vista | Procesador: 2 GHz | Memoria: 2 GB RAM | Gráficos: 256 MB video memory",
                Desarrollador = "ConcernedApe",
                Resenas = new List<string>
                {
                    "Increíblemente relajante y adictivo - 9.5/10",
                    "Perfecto para desconectar del estrés - 10/10"
                }
            },
            new Juego
            {
                Id = 6,
                Titulo = "Hollow Knight: Silksong",
                Descripcion = "Juega como Hornet, princesa protectora de Hallownest, en una aventura épica a través de un reino nuevo y traicionero.",
                ImagenUrl = "https://assets.nintendo.com/image/upload/c_fill,w_1200/q_auto:best/f_auto/dpr_2.0/store/software/switch/70010000020840/60eebc8f7133f685eddbffbe43c8da617ba0a5d699f2008f9c31c6119d1792af",
                Precio = 599.00m,
                Genero = "Metroidvania/Action",
                FechaEstreno = new DateTime(2024, 12, 31), // Fecha estimada
                Requerimientos = "SO: Windows 10 | Procesador: Intel Core i5 | Memoria: 8 GB RAM | Gráficos: NVIDIA GeForce GTX 970",
                Desarrollador = "Team Cherry",
                Resenas = new List<string>
                {
                    "Altamente esperado por la comunidad - Próximamente",
                    "Secuela de uno de los mejores metroidvanias - Próximamente"
                }
            },
            new Juego
            {
                Id = 7,
                Titulo = "Halo: The Master Chief Collection",
                Descripcion = "La colección definitiva de Halo que incluye Halo: Reach, Halo: Combat Evolved Anniversary, Halo 2: Anniversary y más.",
                ImagenUrl = "https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/976730/capsule_616x353.jpg?t=1740682623",
                Precio = 699.00m,
                Genero = "FPS/Action",
                FechaEstreno = new DateTime(2019, 12, 3),
                Requerimientos = "SO: Windows 10 | Procesador: AMD Phenom II X4 960T | Memoria: 8 GB RAM | Gráficos: NVIDIA GeForce GTS 450",
                Desarrollador = "343 Industries",
                Resenas = new List<string>
                {
                    "La colección definitiva para fans de Halo - 9/10",
                    "Excelente trabajo de remasterización - 8.5/10"
                }
            },
            new Juego
            {
                Id = 8,
                Titulo = "Battlefield 2042",
                Descripcion = "Adéntrate en una guerra futurista con batallas a gran escala, vehículos devastadores y armas avanzadas en mundos dinámicos.",
                ImagenUrl = "https://e4z6bdbogrg.exactdn.com/wp-content/uploads/2025/10/battlefield-6-file-ef79acde.jpg.webp?strip=all&lossy=1&ssl=1",
                Precio = 899.00m,
                Genero = "FPS/Action",
                FechaEstreno = new DateTime(2021, 11, 19),
                Requerimientos = "SO: Windows 10 | Procesador: Intel Core i5 6600K | Memoria: 8 GB RAM | Gráficos: NVIDIA GeForce GTX 1050 Ti",
                Desarrollador = "EA DICE",
                Resenas = new List<string>
                {
                    "Batallas épicas y caóticas - 8/10",
                    "Excelente para jugar con amigos - 8.5/10"
                }
            },
            new Juego
            {
                Id = 9,
                Titulo = "Cyberpunk 2077",
                Descripcion = "Conviértete en un mercenario cyberpunk y da forma al futuro de Night City en esta aventura de mundo abierto de RPG y acción.",
                ImagenUrl = "/cyberpunk_2077.jpg",
                Precio = 799.00m,
                Genero = "RPG/Action",
                FechaEstreno = new DateTime(2020, 12, 10),
                Requerimientos = "SO: Windows 10 | Procesador: Intel Core i7-4790 | Memoria: 12 GB RAM | Gráficos: NVIDIA GeForce GTX 1060 6GB",
                Desarrollador = "CD Projekt Red",
                Resenas = new List<string>
                {
                    "Mundo increíble y historia envolvente - 9/10",
                    "Después de parches, es una joya - 9.2/10"
                }
            },
            new Juego
            {
                Id = 10,
                Titulo = "Red Dead Redemption 2",
                Descripcion = "América, 1899. La era del salvaje oeste llega a su fin. Vive la épica historia de Arthur Morgan y la banda de Van der Linde.",
                ImagenUrl = "https://images.ctfassets.net/wn7ipiv9ue5v/Ob9Sm8SJiJl3jes0v2lYd/2a1af00c09c143f9a2d9abac04a1c26b/RGL_RDR2_LargeTile_768x432_R02.jpg",
                Precio = 999.00m,
                Genero = "Action/Aventura",
                FechaEstreno = new DateTime(2019, 11, 5),
                Requerimientos = "SO: Windows 10 | Procesador: Intel Core i7-4770K | Memoria: 12 GB RAM | Gráficos: NVIDIA GeForce GTX 1060 6GB",
                Desarrollador = "Rockstar Games",
                Resenas = new List<string>
                {
                    "Una de las mejores experiencias en gaming - 10/10",
                    "Mundo abierto impresionante - 9.8/10"
                }
            },
            new Juego
            {
                Id = 11,
                Titulo = "The Witcher 3: Wild Hunt",
                Descripcion = "Eres Geralt de Rivia, cazador de monstruos. En un continente devastado por la guerra, deberás encontrar a la niña de la profecía.",
                ImagenUrl = "https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/292030/96b8627588997030e5a6b56ca5e9944756c8f288/capsule_616x353.jpg?t=1761131270",
                Precio = 399.00m,
                Genero = "RPG/Action",
                FechaEstreno = new DateTime(2015, 5, 18),
                Requerimientos = "SO: Windows 7/8/10 | Procesador: Intel CPU Core i5-2500K | Memoria: 6 GB RAM | Gráficos: NVIDIA GPU GeForce GTX 660",
                Desarrollador = "CD Projekt Red",
                Resenas = new List<string>
                {
                    "Obra maestra del RPG moderno - 10/10",
                    "Historia y mundo increíbles - 9.7/10"
                }
            },
            new Juego
            {
                Id = 12,
                Titulo = "God of War (2018)",
                Descripcion = "Embárcate en un viaje emocional y brutal con Kratos y su hijo Atreus a través del reino nórdico de Midgard.",
                ImagenUrl = "https://gaming-cdn.com/images/products/7325/616x353/god-of-war-pc-juego-steam-europe-cover.jpg?v=1744715989",
                Precio = 899.00m,
                Genero = "Action/Aventura",
                FechaEstreno = new DateTime(2022, 1, 14),
                Requerimientos = "SO: Windows 10 | Procesador: Intel i5-2500k | Memoria: 8 GB RAM | Gráficos: NVIDIA GTX 960 4GB",
                Desarrollador = "Santa Monica Studio",
                Resenas = new List<string>
                {
                    "Evolución perfecta de la saga - 10/10",
                    "Combat y historia excepcionales - 9.5/10"
                }
            },
            new Juego
            {
                Id = 13,
                Titulo = "Resident Evil 2 Remake",
                Descripcion = "Revive el horror clásico de Resident Evil 2, completamente reconstruido con gráficos fotorealistas y jugabilidad moderna.",
                ImagenUrl = "https://cdn-ext.fanatical.com/production/product/1280x720/6623a6b1-5f22-4f59-ac72-e251761a2ddb.jpeg",
                Precio = 599.00m,
                Genero = "Survival Horror",
                FechaEstreno = new DateTime(2019, 1, 25),
                Requerimientos = "SO: Windows 7/8/10 | Procesador: Intel Core i5-4460 | Memoria: 8 GB RAM | Gráficos: NVIDIA GeForce GTX 760",
                Desarrollador = "Capcom",
                Resenas = new List<string>
                {
                    "El remake que todos soñábamos - 9/10",
                    "Terror y acción perfectamente equilibrados - 9.2/10"
                }
            },
            new Juego
            {
                Id = 14,
                Titulo = "Silent Hill 2 Remake",
                Descripcion = "Regresa a la ciudad de Silent Hill en esta reimaginación del clásico de horror psicológico con tecnología moderna.",
                ImagenUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/2124490/capsule_616x353.jpg?t=1744248682",
                Precio = 1199.00m,
                Genero = "Survival Horror",
                FechaEstreno = new DateTime(2024, 10, 8),
                Requerimientos = "SO: Windows 10/11 | Procesador: Intel Core i7-8700K | Memoria: 16 GB RAM | Gráficos: NVIDIA GeForce RTX 2080",
                Desarrollador = "Bloober Team",
                Resenas = new List<string>
                {
                    "Fiel al original con mejoras impresionantes - 9/10",
                    "Atmósfera inquietante y gráficos excelentes - 8.8/10"
                }
            },
            new Juego
            {
                Id = 15,
                Titulo = "Alan Wake II",
                Descripcion = "Una intensa saga de survival horror que sigue a Alan Wake, un escritor atrapado en una pesadilla, y a Saga Anderson, un agente del FBI.",
                ImagenUrl = "https://cdn1.epicgames.com/offer/c4763f236d08423eb47b4c3008779c84/EGS_AlanWake2_RemedyEntertainment_S1_2560x1440-ec44404c0b41bc457cb94cd72cf85872",
                Precio = 999.00m,
                Genero = "Survival Horror",
                FechaEstreno = new DateTime(2023, 10, 27),
                Requerimientos = "SO: Windows 10/11 | Procesador: Intel i7-10700 | Memoria: 16 GB RAM | Gráficos: NVIDIA GeForce RTX 3070",
                Desarrollador = "Remedy Entertainment",
                Resenas = new List<string>
                {
                    "Innovador en narrativa y gameplay - 9.5/10",
                    "Una experiencia de terror única - 9/10"
                }
            },
            new Juego
            {
                Id = 16,
                Titulo = "Resident Evil 9: Requiem",
                Descripcion = "La próxima entrega de la aclamada saga de survival horror. Detalles bajo embargo hasta nuevo anuncio.",
                ImagenUrl = "https://cdn.hobbyconsolas.com/sites/navi.axelspringer.es/public/media/image/2025/06/resident-evil-9-requiem-4332969.jpg?tf=3840x",
                Precio = 1399.00m,
                Genero = "Survival Horror",
                FechaEstreno = new DateTime(2026, 2, 27),
                Requerimientos = "Por anunciar",
                Desarrollador = "Capcom",
                Resenas = new List<string>
                {
                    "Altamente anticipado por fans - Próximamente",
                    "La evolución del survival horror - Próximamente"
                }
            }

        };

        public Juego ObtenerJuegoPorId(int id)
        {
            return _juegos.FirstOrDefault(j => j.Id == id) ?? new Juego();
        }

        public List<Juego> ObtenerTodosLosJuegos()
        {
            return _juegos;
        }
    }
}
