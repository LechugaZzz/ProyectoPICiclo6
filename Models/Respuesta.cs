namespace BackProyectoIntegrador.Models
{
    public class Respuesta
    {
        public int idrespuesta { get; set; }
        public Evaluacion evaluacion { get; set; }
        public int idevaluacion { get; set; }

        public int idpregunta { get; set; }
        public string pregunta { get; set; }
        public int valor { get; set; }
    }
}
