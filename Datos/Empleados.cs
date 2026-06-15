using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class Empleados : Conexion
    {
        public bool BuscarEmpleado(string documento)
        {
            string query = "select count(*) from Empleados where Documento = @Documento";
            using (SqlConnection con = new SqlConnection(AccesoCadena()))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Documento", documento);
                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }
        public bool CargarNuevoEmpleado(string nombre, string apellido,string documento,int sexo,string genero,string fecha_nac, string telefono, string mail, string calle, int numero, int piso, string departamento,int idpartido, int idlocalidad)
        {
            string querydireccion = "insert into Direcciones (Calle, Numero, Piso, Departamento,IdLocalidad) VALUES (@Calle, @Numero, @Piso, @Departamento, @IdLocalidad); " + "SELECT SCOPE_IDENTITY();";
            string query = "insert into Empleados (Nombre, Apellido, Documento, Sexo, Genero, Fecha_Nac, Telefono, Mail,IdDireccion) VALUES (@Nombre, @Apellido, @Documento, @Sexo, @Genero , @FechaNac,@Telefono, @Mail, @IdDireccion); " + "SELECT SCOPE_IDENTITY();";
            

            using (SqlConnection con = new SqlConnection(AccesoCadena()))
            {
                con.Open();
                using (SqlTransaction tras = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdDireccion = new SqlCommand(querydireccion, con, tras))
                        {
                            cmdDireccion.Parameters.AddWithValue("@Calle", calle);
                            cmdDireccion.Parameters.AddWithValue("@Numero", numero);
                            cmdDireccion.Parameters.AddWithValue("@Piso", piso);
                            cmdDireccion.Parameters.AddWithValue("@Departamento", departamento);
                            cmdDireccion.Parameters.AddWithValue("@IdLocalidad", idlocalidad);

                            int idDireccion = Convert.ToInt32(cmdDireccion.ExecuteScalar());

                            using (SqlCommand cmdEmpleado = new SqlCommand(query, con, tras))
                            {
                                cmdEmpleado.Parameters.AddWithValue("@Nombre", nombre);
                                cmdEmpleado.Parameters.AddWithValue("@Apellido", apellido);
                                cmdEmpleado.Parameters.AddWithValue("@Documento", documento);
                                cmdEmpleado.Parameters.AddWithValue("@Sexo", sexo);
                                cmdEmpleado.Parameters.AddWithValue("@Genero", genero);
                                cmdEmpleado.Parameters.AddWithValue("@FechaNac", fecha_nac);
                                cmdEmpleado.Parameters.AddWithValue("@Telefono", telefono);
                                cmdEmpleado.Parameters.AddWithValue("@Mail", mail);
                                cmdEmpleado.Parameters.AddWithValue("@IdDireccion", idDireccion);

                                int count = Convert.ToInt32(cmdEmpleado.ExecuteNonQuery());

                                tras.Commit();
                                return count > 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        tras.Rollback();
                        return false;

                    }
                }
            }
        }
    }
}
