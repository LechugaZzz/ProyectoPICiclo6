using BackProyectoIntegrador.Service.DTO;
using BackProyectoIntegrador.Service.Impl;
using BackProyectoIntegrador.Service.Serv;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackProyectoIntegrador.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EvaluacionController : ControllerBase
    {
        private readonly IEvaluacionService _service;

        public EvaluacionController(IEvaluacionService service)
        {
            _service = service;
        }

        [HttpPost("crear")]
        public IActionResult CrearEvaluacion(int idusuario)
        {
            var idEvaluacion = _service.CrearEvaluacion(idusuario);
            return Ok(new { idevaluacion = idEvaluacion });
        }


        [HttpPost("respuesta")]
        public IActionResult RegistrarRespuesta([FromBody]EvaluacionRequest request)
        {
            _service.RegistrarEvaluacion(request.IdEvaluacion, request.Pregunta, request.Valor);
            return Ok();
        }



        [HttpPost("calcular")]
        public IActionResult Calcular(int idevaluacion) 
        {
        var resultado = _service.CalcularResultado(idevaluacion);
            return Ok(new 
            {
            puntaje = resultado.total,
            perfil=resultado.perfil,
            clasificacion=resultado.clasificacion,
            feedback=resultado.feedback,
            reintentar=resultado.reintentar

            });
        }


    }
}
