namespace BackProyectoIntegrador.Models
{
    public class ResultadoPerfil
    {
        public int idresultado { get; set; }
        public Evaluacion evaluacion { get; set; }
        public int idevaluacion { get; set; }
        public int puntajetotal { get; set; }
        public Pefil perfil { get; set; }
        public int idperfil { get; set; }
        public string clasificacion { get; set; }
        public int feedback { get; set; }
        public bool reintentar { get; set; }
    }
}
