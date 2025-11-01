using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;

namespace PIA_STIM.Controllers
{
    public class CarritoController : Controller
    {
        private readonly CarritoService _carritoService = new CarritoService();

        public IActionResult Index()
        {
            var productos = _carritoService.ObtenerCarrito();
            ViewBag.Total = productos.Sum(p => p.Precio);
            return View(productos);
        }

        public IActionResult Eliminar(int id)
        {
            _carritoService.EliminarProducto(id);
            return RedirectToAction("Index");
        }
        public IActionResult Factura(string nombre)
        {
            var productos = _carritoService.ObtenerCarrito();
            var total = productos.Sum(p => p.Precio);

            // Aquí podrías generar un PDF o mostrar una vista con los datos
            ViewBag.Nombre = nombre;
            ViewBag.Total = total;
            return View(productos);
        }

        public FileResult GenerarFacturaPDF(string nombre)
        {
            var productos = _carritoService.ObtenerCarrito();
            var total = productos.Sum(p => p.Precio);

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);
                    page.Size(PageSizes.A4);

                    page.Header()
                        .Text("Factura STIM")
                        .FontSize(20)
                        .Bold()
                        .AlignCenter();

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Cliente: {nombre}").FontSize(14);
                        col.Item().Text($"Fecha: {DateTime.Now:dd/MM/yyyy}").FontSize(12);
                        col.Item().Text(" ");

                        // Tabla de productos
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Título
                                columns.RelativeColumn(2); // Publicado por
                                columns.RelativeColumn(1); // Precio
                            });

                            // Encabezados
                            table.Header(header =>
                            {
                                header.Cell().Text("Producto").Bold();
                                header.Cell().Text("Publicado por").Bold();
                                header.Cell().Text("Precio").Bold();
                            });

                            // Filas dinámicas
                            foreach (var producto in productos)
                            {
                                table.Cell().Text(producto.Titulo);
                                table.Cell().Text(producto.PublicadoPor);
                                table.Cell().Text(producto.Precio.ToString("C"));
                            }
                        });

                        col.Item().Text(" ");
                        col.Item().AlignRight().Text($"Total: {total.ToString("C")}").FontSize(14).Bold();
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Gracias por tu compra en STIM")
                        .FontSize(10);
                });
            });

            var stream = new MemoryStream();
            pdf.GeneratePdf(stream);
            return File(stream.ToArray(), "application/pdf", "FacturaStim.pdf");
        }
    }

}
