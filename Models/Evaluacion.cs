namespace BackProyectoIntegrador.Models
{
    public class Evaluacion
    {
        public int idevaluacion { get; set; }
        public Usuario usuario { get; set; }
        public int idusuario { get; set; }
        public DateTime fecha { get; set; }
    }
}
