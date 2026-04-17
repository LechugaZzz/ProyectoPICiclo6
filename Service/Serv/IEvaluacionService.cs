namespace BackProyectoIntegrador.Service.Serv
{
    public interface IEvaluacionService
    {
        int CrearEvaluacion(int idusuario);
        void RegistrarEvaluacion(int idevaluacion, string pregunta, int valor);
        (int total,int perfil,string clasificacion,int feedback,bool reintentar) CalcularResultado(int idevaluacion);
        
        void guardarResultado(int idevaluacion, int puntajetotal, int idperfil, string clasificacion, int feedback, bool reintentar);
    }
}
