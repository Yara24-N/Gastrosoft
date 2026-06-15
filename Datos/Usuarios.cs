using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Datos
{
    public class Usuarios : Conexion
    {
        public bool AgregarUsuario(string usuario, string hashpass)
        {
            string query = $"insert into Usuarios(Usuario,HashContraseña)values('{usuario}','{hashpass}')";
            using (SqlConnection conn = new SqlConnection(AccesoCadena()))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    int count = Convert.ToInt32(cmd.ExecuteNonQuery());

                    conn.Close();

                    return count > 0;
                }
            }  
        }
    }
}
