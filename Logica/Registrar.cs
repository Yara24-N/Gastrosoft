using Datos;
using Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class Registrar
    {
        public bool RegistrarEmpleado(string nombre, string apellido, string fechaNacimiento,string documento,bool sexo,string genero, string telefono, string mail, string calle, int numero, int piso, string departamento,
        int idpartido, int idlocalidad)
        {
            Empleados emp = new Empleados();
            if (!emp.BuscarEmpleado(documento))
            {
                return emp.CargarNuevoEmpleado(nombre, apellido, documento, Convert.ToInt32(sexo), genero, fechaNacimiento, telefono, mail, calle, numero, piso, departamento, idpartido, idlocalidad);
            }
            else
            {
                return false;
            }
        }
    }
}
