using System.Data;
using MySqlConnector;

namespace Asistencia.Clases
{
    internal class Datos
    {
        // La contraseña no va en el código. Se lee de una variable de entorno (ver README.md).
        private readonly string cadenaConexion =
            Environment.GetEnvironmentVariable("ASISTENCIA_DB")
            ?? throw new InvalidOperationException("Falta la variable de entorno ASISTENCIA_DB. Revisa README.md.");

        // Cada llamada abre su propia conexión, porque varios hilos usan esta clase al mismo tiempo.
        public DataSet? ejecutar(string comando, params MySqlParameter[] parametros)
        {
            try
            {
                using MySqlConnection conexion = new MySqlConnection(cadenaConexion);
                using MySqlCommand cmd = new MySqlCommand(comando, conexion);
                cmd.Parameters.AddRange(parametros);
                using MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar el comando: " + ex.Message);
                return null;
            }
        }

        public bool ejecutarComando(string comando, params MySqlParameter[] parametros)
        {
            try
            {
                using MySqlConnection conexion = new MySqlConnection(cadenaConexion);
                conexion.Open();
                using MySqlCommand cmd = new MySqlCommand(comando, conexion);
                cmd.Parameters.AddRange(parametros);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar el comando: " + ex.Message);
                return false;
            }
        }
    }
}
