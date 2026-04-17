namespace BackProyectoIntegrador.Service.Serv
{
    public interface IUsuario
    {
        int Registrar(string nombre, string correo, string password);
    }
}
