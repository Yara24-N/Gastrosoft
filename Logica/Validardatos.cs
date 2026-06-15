using Datos;
using Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class Validardatos
    {
        public bool Validar(string usuariolog,string contrasenalog) 
        {
            string hash = ConvertirHash.GenerateSHA256Hash(contrasenalog, usuariolog);
            IniciarSesion iniciar = new IniciarSesion();
            if (!iniciar.Conectar(usuariolog,hash))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
