namespace BackProyectoIntegrador.Service.Impl
{
    using BackProyectoIntegrador.Data;
    using BackProyectoIntegrador.Models;
    using BackProyectoIntegrador.Service.Serv;
    using Microsoft.Data.SqlClient;
    using System.Data;

    public class EvaluacionServiceImpl : IEvaluacionService
    {
        private readonly ConexionDB _conexionDB;

        public EvaluacionServiceImpl(ConexionDB conexionDB)
        {
            _conexionDB = conexionDB;
        }


        public int CrearEvaluacion(int idusuario)
        {
           using var cn = _conexionDB.GetConnection();
            using var cmd = new SqlCommand("sp_CrearEvaluacion", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id_usuario", idusuario);
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void guardarResultado(int idevaluacion, int puntajetotal, int idperfil, string clasificacion, int feedback, bool reintentar)
        {
            using var cn = _conexionDB.GetConnection();

                 string query = @"INSERT INTO ResultadoPerfil 
            (id_evaluacion, puntaje_total, id_perfil, clasificacion, feedback, puede_reintentar)
            VALUES (@idevaluacion, @total, @perfil, @clasificacion, @feedback, @puedeReintentar)";

            using var cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@idevaluacion", idevaluacion);
            cmd.Parameters.AddWithValue("@total", puntajetotal);
            cmd.Parameters.AddWithValue("@perfil", idperfil);
            cmd.Parameters.AddWithValue("@clasificacion", clasificacion);
            cmd.Parameters.AddWithValue("@feedback", feedback);
            cmd.Parameters.AddWithValue("@puedeReintentar", reintentar);

            cn.Open();
            cmd.ExecuteNonQuery();
        }

        public void RegistrarEvaluacion(int idevaluacion, string pregunta, int valor)
        {
            using var cn = _conexionDB.GetConnection();
            using var cmd = new SqlCommand("sp_RegistrarRespuesta", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id_Evaluacion", idevaluacion);
            cmd.Parameters.AddWithValue("@pregunta", pregunta);
            cmd.Parameters.AddWithValue("@valor", valor);
            cn.Open();
            cmd.ExecuteNonQuery();  
        }

        (int total, int perfil, string clasificacion, int feedback, bool reintentar) IEvaluacionService.CalcularResultado(int idevaluacion)
        {
            using var cn = _conexionDB.GetConnection();
            using var cmd = new SqlCommand("sp_CalcularResultado", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id_evaluacion", idevaluacion);

            cn.Open();

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                int total = Convert.ToInt32(reader["puntaje total"]);
                int perfil = Convert.ToInt32(reader["idperfil"]);

                string clasificacion;
                int feedback;
                bool puedeReintentar;

                if (total <= 5)
                {
                    clasificacion = "limitado";
                    feedback = 0;
                    puedeReintentar = true;
                }
                else if (total <= 8)
                {
                    clasificacion = "bueno";
                    feedback = 1;
                    puedeReintentar = false;
                }
                else
                {
                    clasificacion = "optimo";
                    feedback = 2;
                    puedeReintentar = false;
                }

                
                guardarResultado(idevaluacion, total, perfil, clasificacion, feedback, puedeReintentar);

                return (total, perfil, clasificacion, feedback, puedeReintentar);
            }

            return (0, 0, "", 0, false);
        }
    }
}