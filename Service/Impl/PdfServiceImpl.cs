using BackProyectoIntegrador.Service.Serv;
using DinkToPdf;
using DinkToPdf.Contracts;

namespace BackProyectoIntegrador.Service.Impl
{
    public class PdfServiceImpl : IPdfService
    {
        private readonly IConverter _converter;

        public PdfServiceImpl(IConverter converter)
        {
            _converter = converter;
        }

        public byte[] GenerarPdfDesdeHtml(string contenidoHtml)
        {
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                },
                Objects = {
                    new ObjectSettings() {
                        PagesCount = true,
                        HtmlContent = contenidoHtml,
                        WebSettings = { DefaultEncoding = "utf-8" },
                        HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Página [page] de [toPage]", Line = true },
                        FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "YanchaiTech - Informe Estratégico" }
                    }
                }
            };

            return _converter.Convert(doc);
        }
    }
}

