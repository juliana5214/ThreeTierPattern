using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class BLLLogin
    {
        private DALLogin loginDAL = new DALLogin();

        public bool login(string usuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(usuario))
                throw new Exception("Por favor complete todos los campos");

            if (string.IsNullOrWhiteSpace(contrasena))
                throw new Exception("Por favor complete todos los campos");
            if (usuario.Length > 50)
                throw new Exception("El usuario no puede tener más de 50 caracteres.");

            if (contrasena.Length > 50)
                throw new Exception("La contraseña no puede tener más de 50 caracteres.");

            return loginDAL.iniciarSesion(usuario.Trim(), contrasena.Trim());
        }
    }
}
