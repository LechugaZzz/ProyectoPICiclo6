using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BackProyectoIntegrador.Service.Impl;
using System.Data;
using Microsoft.Data.SqlClient;
using BackProyectoIntegrador.Service.DTO;
using BackProyectoIntegrador.Service.Serv;

namespace BackProyectoIntegrador.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuario _service;

        public UsuarioController(IUsuario service)
        {
            _service = service;
        } 

        [HttpPost ("registrar")]
        public IActionResult Registrar([FromBody]UsuarioRequest request)
        {
            var id = _service.Registrar(request.Nombre,request.Correo, request.Password);
            return Ok(new { idusuario = id });
        }
    }
}
