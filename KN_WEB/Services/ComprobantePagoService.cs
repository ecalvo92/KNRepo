using KN_WEB.EF;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace KN_WEB.Services
{
    public class ComprobantePagoService
    {
        private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;
        private const string FormatoFecha = "dd/MM/yyyy hh:mm tt";

        // Requiere que el pago tenga cargados tUsuario y tPagoDetalle con su tLibro.
        public string GenerarHtml(tPago pago)
        {
            var ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "recursos", "ComprobantePago.html");

            var filas = new StringBuilder();
            foreach (var detalle in pago.tPagoDetalle)
            {
                filas.Append("<tr>")
                    .Append("<td style=\"padding:8px;border-bottom:1px solid #eeeeee;\">").Append(WebUtility.HtmlEncode(detalle.tLibro.Titulo)).Append("</td>")
                    .Append("<td style=\"padding:8px;border-bottom:1px solid #eeeeee;\">").Append(WebUtility.HtmlEncode(detalle.tLibro.Autor)).Append("</td>")
                    .Append("<td align=\"right\" style=\"padding:8px;border-bottom:1px solid #eeeeee;\">").Append(detalle.Cantidad).Append("</td>")
                    .Append("<td align=\"right\" style=\"padding:8px;border-bottom:1px solid #eeeeee;\">&#8353; ").Append(detalle.Precio.ToString("N2", Cultura)).Append("</td>")
                    .Append("</tr>");
            }

            return File.ReadAllText(ruta, Encoding.UTF8)
                .Replace("{{Nombre}}", WebUtility.HtmlEncode(pago.tUsuario.NombreCompleto))
                .Replace("{{IdPago}}", pago.IdPago.ToString())
                .Replace("{{Fecha}}", pago.FechaPago.ToString(FormatoFecha, Cultura))
                .Replace("{{Cantidad}}", pago.CantidadPagada.ToString())
                .Replace("{{Total}}", pago.TotalPagado.ToString("N2", Cultura))
                .Replace("{{Filas}}", filas.ToString())
                .Replace("{{Anio}}", DateTime.Now.Year.ToString());
        }

        public byte[] GenerarPdf(tPago pago)
        {
            const double margen = 40;
            const double limiteInferior = 790;
            const double altoFila = 22;

            var opciones = new XPdfFontOptions(PdfFontEncoding.Unicode);
            var fuenteTitulo = new XFont("Arial", 20, XFontStyle.Bold, opciones);
            var fuenteTexto = new XFont("Arial", 11, XFontStyle.Regular, opciones);
            var fuenteNegrita = new XFont("Arial", 11, XFontStyle.Bold, opciones);

            // Columnas de la tabla: Libro, Autor, Cantidad, Precio
            var anchos = new[] { 195.0, 160.0, 55.0, 105.0 };
            var anchoTabla = anchos.Sum();

            using (var documento = new PdfDocument())
            {
                documento.Info.Title = "Comprobante de pago #" + pago.IdPago;

                XGraphics gfx = null;
                double y = 0;

                Action<string, XFont, double, double, double, XStringFormat> escribir = (texto, fuente, x, ancho, alto, formato) =>
                {
                    while (gfx.MeasureString(texto, fuente).Width > ancho - 8 && texto.Length > 1)
                        texto = texto.Substring(0, texto.Length - 1);

                    gfx.DrawString(texto, fuente, XBrushes.Black, new XRect(x + 4, y, ancho - 8, alto), formato);
                };

                Action nuevaPagina = () =>
                {
                    if (gfx != null) gfx.Dispose();
                    var pagina = documento.AddPage();
                    pagina.Size = PdfSharp.PageSize.A4;
                    gfx = XGraphics.FromPdfPage(pagina);
                    y = margen;
                };

                Action encabezadoTabla = () =>
                {
                    gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(230, 235, 241)), margen, y, anchoTabla, altoFila);
                    var x = margen;
                    var titulos = new[] { "Libro", "Autor", "Cant.", "Precio" };
                    for (var i = 0; i < titulos.Length; i++)
                    {
                        escribir(titulos[i], fuenteNegrita, x, anchos[i], altoFila, i >= 2 ? XStringFormats.CenterRight : XStringFormats.CenterLeft);
                        x += anchos[i];
                    }
                    y += altoFila;
                };

                nuevaPagina();

                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(11, 92, 171)), margen, y, anchoTabla, 50);
                gfx.DrawString("Comprobante de pago", fuenteTitulo, XBrushes.White, new XRect(margen, y, anchoTabla, 50), XStringFormats.Center);
                y += 70;

                var datos = new[]
                {
                    "Factura #: " + pago.IdPago,
                    "Cliente: " + pago.tUsuario.NombreCompleto,
                    "Fecha: " + pago.FechaPago.ToString(FormatoFecha, Cultura),
                    "Libros comprados: " + pago.CantidadPagada
                };

                foreach (var linea in datos)
                {
                    escribir(linea, fuenteTexto, margen, anchoTabla, 18, XStringFormats.CenterLeft);
                    y += 18;
                }

                y += 14;
                encabezadoTabla();

                foreach (var detalle in pago.tPagoDetalle)
                {
                    if (y + altoFila > limiteInferior)
                    {
                        nuevaPagina();
                        encabezadoTabla();
                    }

                    var x = margen;
                    escribir(detalle.tLibro.Titulo, fuenteTexto, x, anchos[0], altoFila, XStringFormats.CenterLeft);
                    x += anchos[0];
                    escribir(detalle.tLibro.Autor, fuenteTexto, x, anchos[1], altoFila, XStringFormats.CenterLeft);
                    x += anchos[1];
                    escribir(detalle.Cantidad.ToString(), fuenteTexto, x, anchos[2], altoFila, XStringFormats.CenterRight);
                    x += anchos[2];
                    escribir("\u20A1 " + detalle.Precio.ToString("N2", Cultura), fuenteTexto, x, anchos[3], altoFila, XStringFormats.CenterRight);

                    y += altoFila;
                    gfx.DrawLine(XPens.LightGray, margen, y, margen + anchoTabla, y);
                }

                if (y + altoFila > limiteInferior)
                    nuevaPagina();

                y += 6;
                escribir("Total pagado", fuenteNegrita, margen, anchoTabla - anchos[3], altoFila, XStringFormats.CenterRight);
                escribir("\u20A1 " + pago.TotalPagado.ToString("N2", Cultura), fuenteNegrita, margen + anchoTabla - anchos[3], anchos[3], altoFila, XStringFormats.CenterRight);

                gfx.Dispose();

                using (var ms = new MemoryStream())
                {
                    documento.Save(ms, false);
                    return ms.ToArray();
                }
            }
        }
    }
}
