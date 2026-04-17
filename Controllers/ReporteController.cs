using BackProyectoIntegrador.Service.Serv;
using Microsoft.AspNetCore.Mvc;
using DinkToPdf.Contracts;

namespace BackProyectoIntegrador.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReporteController : Controller
    {
        private readonly IMarketingService _marketingService;
        private readonly IPdfService _pdfService;
        public ReporteController(IMarketingService marketingService, IPdfService pdfService)
        {
            _marketingService = marketingService;
            _pdfService = pdfService;
        }

      
        [HttpGet("datos/{idEvaluacion}")]
        public IActionResult ObtenerDatosInforme(int idEvaluacion)
        {
            var reporte = _marketingService.GenerarReporteFinal(idEvaluacion);
            if (reporte == null)
            {
                return NotFound(new { mensaje = "No se encontraron resultados para generar el informe." });
            }
            return Ok(reporte);
        }

       
        [HttpGet("descargar-pdf/{idEvaluacion}")]
        public IActionResult DescargarPdf(int idEvaluacion)
        {
            var reporte = _marketingService.GenerarReporteFinal(idEvaluacion);
            if (reporte == null) return NotFound();

    
            string htmlContent = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; padding: 30px; color: #333; }}
                        .header {{ text-align: center; border-bottom: 2px solid #0056b3; margin-bottom: 20px; }}
                        .section {{ margin-bottom: 25px; padding: 15px; border: 1px solid #eee; border-radius: 8px; }}
                        h1 {{ color: #0056b3; }}
                        h2 {{ color: #007bff; border-left: 5px solid #007bff; padding-left: 10px; }}
                        .data-row {{ margin-bottom: 8px; }}
                        .label {{ font-weight: bold; color: #555; }}
                        .footer {{ text-align: center; font-size: 10px; margin-top: 50px; color: #888; }}
                    </style>
                </head>
                <body>
                    <div class='header'>
                        <h1>YanchaiTech - Informe Estratégico</h1>
                        <p>Resultados Finales de Análisis de Comportamiento</p>
                    </div>

                    <div class='section'>
                        <h2>1. Información General</h2>
                        <div class='data-row'><span class='label'>Usuario:</span> {reporte.NombreUsuario}</div>
                        <div class='data-row'><span class='label'>Fecha:</span> {reporte.FechaEvaluacion:dd/MM/yyyy}</div>
                        <div class='data-row'><span class='label'>Puntaje Total:</span> {reporte.PuntajeTotal} puntos</div>
                        <div class='data-row'><span class='label'>Clasificación:</span> {reporte.Clasificacion}</div>
                    </div>

                    <div class='section'>
                        <h2>2. Buyer Persona (Cliente Ideal)</h2>
                        <div class='data-row'><span class='label'>Perfil:</span> {reporte.BuyerPersona.PerfilNombre}</div>
                        <div class='data-row'><span class='label'>Rango de Edad:</span> {reporte.BuyerPersona.EdadRango}</div>
                        <div class='data-row'><span class='label'>Motivaciones:</span> {reporte.BuyerPersona.Motivaciones}</div>
                        <div class='data-row'><span class='label'>Canales:</span> {reporte.BuyerPersona.CanalesDigitales}</div>
                    </div>

                    <div class='section'>
                        <h2>3. Posicionamiento Estratégico</h2>
                        <div class='data-row'><span class='label'>Propuesta de Valor:</span> {reporte.Posicionamiento.PropuestaValor}</div>
                        <div class='data-row'><span class='label'>Ventaja Competitiva:</span> {reporte.Posicionamiento.VentajaCompetitiva}</div>
                        <div class='data-row'><span class='label'>Estrategia Sugerida:</span> {reporte.Posicionamiento.EstrategiaSugerida}</div>
                    </div>

                    <div class='footer'>
                        Este documento es un entregable del Sprint 2 - Proyecto Integrador
                    </div>
                </body>
                </html>";

            try
            {
                var pdfFile = _pdfService.GenerarPdfDesdeHtml(htmlContent);
                string fileName = $"Informe_Estrategico_{idEvaluacion}.pdf";

                return File(pdfFile, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al generar el PDF", error = ex.Message });
            }
        }
    }
}
