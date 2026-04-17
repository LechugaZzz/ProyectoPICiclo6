using BackProyectoIntegrador.Data;
using BackProyectoIntegrador.Service.Serv;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BackProyectoIntegrador.Service.Impl
{
    public class UsuarioImpl : IUsuario

    {
        private readonly ConexionDB _conexion;

        public UsuarioImpl(ConexionDB conexion) 
        {
            _conexion = conexion;
        }
        public int Registrar(string nombre, string correo, string password)
        {
            using var cn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_RegistrarUsuario", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@correo", correo);
            cmd.Parameters.AddWithValue("@password", password);

            cn.Open();

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
