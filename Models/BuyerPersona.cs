namespace BackProyectoIntegrador.Models
{
    public class BuyerPersona
    {
        public int idbuyerpersona { get; set; }
        public int idevaluacion { get; set; }
        public Evaluacion evaluacion { get; set; }
        public string perfil_nombre { get; set; }
        public string edad_rango { get; set; }
        public string intereses { get; set; }
        public string conducta_compra { get; set; }
        public string canales_digitales { get; set; }
    }
}
