namespace BackProyectoIntegrador.Data
{
    using Microsoft.Data.SqlClient;
    public class ConexionDB
    {
        private readonly string _ConnectionString;
        public ConexionDB(IConfiguration config) 
        {
            _ConnectionString = config.GetConnectionString("DefaultConnection");
        }

        public SqlConnection GetConnection() 
        {
        return new SqlConnection(_ConnectionString);
        }
    }
}
