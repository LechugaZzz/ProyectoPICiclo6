using BackProyectoIntegrador.Service.DTO;
using BackProyectoIntegrador.Service.Serv;

namespace BackProyectoIntegrador.Service.Impl
{
    public class MarketingServiceImpl : IMarketingService
    {
        private readonly IEvaluacionService _evaluacionService;

        public MarketingServiceImpl(IEvaluacionService evaluacionService)
        {
            _evaluacionService = evaluacionService;
        }
        public ReporteFinalDTO GenerarReporteFinal(int idEvaluacion)
        {
            var resultadoBase = _evaluacionService.CalcularResultado(idEvaluacion);

            return new ReporteFinalDTO
            {
                NombreUsuario = "Pepito", // Aquí podrías buscar el nombre real en tu BD
                FechaEvaluacion = System.DateTime.Now,
                PuntajeTotal = resultadoBase.total,
                Clasificacion = resultadoBase.clasificacion,
                BuyerPersona = ObtenerBuyerPersona(idEvaluacion),
                Posicionamiento = ObtenerPosicionamiento(idEvaluacion)
            };
        }

        public BuyerPersonaResponse ObtenerBuyerPersona(int idEvaluacion)
        {
            var resultado = _evaluacionService.CalcularResultado(idEvaluacion);

       
            if (resultado.total >= 15)
            {
                return new BuyerPersonaResponse
                {
                    PerfilNombre = "Innovador Tecnológico",
                    EdadRango = "18 - 35 años",
                    Motivaciones = "Busca eficiencia y vanguardia en herramientas digitales.",
                    CanalesDigitales = "LinkedIn, GitHub, Tech Blogs",
                    ComportamientoCompra = "Decisión rápida basada en especificaciones técnicas."
                };
            }
            else
            {
                return new BuyerPersonaResponse
                {
                    PerfilNombre = "Consumidor Tradicional",
                    EdadRango = "36 - 60 años",
                    Motivaciones = "Busca seguridad, confianza y soporte humano.",
                    CanalesDigitales = "Facebook, Correo Electrónico",
                    ComportamientoCompra = "Investiga mucho antes de comprar; valora reseñas."
                };
            }
        }

        public PosicionamientoResponse ObtenerPosicionamiento(int idEvaluacion)
        {
            var resultado = _evaluacionService.CalcularResultado(idEvaluacion);

            return new PosicionamientoResponse
            {
                VentajaCompetitiva = resultado.total > 10 ? "Liderazgo en Producto" : "Cercanía al Cliente",
                PropuestaValor = "Soluciones inteligentes para problemas complejos.",
                ConceptoPosicionamiento = "La plataforma más confiable del sector educativo.",
                EstrategiaSugerida = resultado.reintentar ? "Estrategia de penetración de mercado" : "Estrategia de diferenciación"
            };
        }
    }
}
