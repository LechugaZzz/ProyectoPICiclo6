namespace BackProyectoIntegrador.Service.DTO
{
    public class ReporteFinalDTO
    {
        // Datos del Usuario y Evaluación
        public string NombreUsuario { get; set; }
        public DateTime FechaEvaluacion { get; set; }

        // Resultados del Sprint 1 (Vienen de tu clase ResultadoPerfil)
        public int PuntajeTotal { get; set; }
        public string Clasificacion { get; set; }

        // Resultados del Sprint 2 (Nuevos)
        public BuyerPersonaResponse BuyerPersona { get; set; }
        public PosicionamientoResponse Posicionamiento { get; set; } 
    
    }
}
