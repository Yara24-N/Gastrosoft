using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Datos
{
    public class IniciarSesion : Conexion
    {
        SqlCommand command;
        SqlConnection connection;
        
        public bool Conectar(string user ,string hashd)
        {
            try
            {
                string query = $"select 1 from Usuarios where Usuario ='{user}'and HashContraseña = '{hashd}'";

                connection = new SqlConnection(AccesoCadena());
                command = new SqlCommand(query, connection);

                connection.Open();

                int count = Convert.ToInt32(command.ExecuteScalar());

                connection.Close();

                return count > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
