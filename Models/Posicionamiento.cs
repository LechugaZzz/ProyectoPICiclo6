namespace BackProyectoIntegrador.Models
{
    public class Posicionamiento
    {
        public int idposicionamiento { get; set; }
        public int idevaluacion { get; set; }
        public Evaluacion evaluacion { get; set; }
        public string ventaja_competitiva { get; set; }
        public string propuesta_valor { get; set; }
        public string estrategia_sugerida { get; set; }
    }
}
