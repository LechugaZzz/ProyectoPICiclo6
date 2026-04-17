using BackProyectoIntegrador.Service.Serv;
using Microsoft.AspNetCore.Mvc;

namespace BackProyectoIntegrador.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarketingController : Controller
    {
        private readonly IMarketingService _marketingService;
        public MarketingController(IMarketingService marketingService)
        {
            _marketingService = marketingService;
        }


        [HttpGet("buyer-persona/{idEvaluacion}")]
        public IActionResult GetBuyerPersona(int idEvaluacion)
        {
            var response = _marketingService.ObtenerBuyerPersona(idEvaluacion);
            if (response == null)
            {
                return NotFound(new { mensaje = "No se pudo generar el Buyer Persona para esta evaluación." });
            }
            return Ok(response);
        }

    
        [HttpGet("posicionamiento/{idEvaluacion}")]
        public IActionResult GetPosicionamiento(int idEvaluacion)
        {
            var response = _marketingService.ObtenerPosicionamiento(idEvaluacion);
            if (response == null)
            {
                return NotFound(new { mensaje = "No se pudo calcular el posicionamiento." });
            }
            return Ok(response);
        }

     
        [HttpGet("informe-final/{idEvaluacion}")]
        public IActionResult GetInformeFinal(int idEvaluacion)
        {
            var reporte = _marketingService.GenerarReporteFinal(idEvaluacion);
            if (reporte == null)
            {
                return BadRequest(new { mensaje = "La evaluación aún no cuenta con resultados suficientes para el informe." });
            }
            return Ok(reporte);
        }
    }
}
