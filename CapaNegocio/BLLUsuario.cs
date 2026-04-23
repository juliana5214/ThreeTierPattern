using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class BLLUsuario
    {
        private DALUsuario usuarioDAL = new DALUsuario();

        public void create(string usuario, string contrasena, int intentos, double nivelSeg, DateTime fechaRegistro) {
            if (string.IsNullOrWhiteSpace(usuario))
                throw new Exception("Debe ingresar el usuario.");

            if (string.IsNullOrWhiteSpace(contrasena))
                throw new Exception("Debe ingresar la contraseña.");

            if (intentos < 0)
                throw new Exception("Intentos no puede ser negativo.");

            if (nivelSeg < 0)
                throw new Exception("Nivel de seguridad no puede ser negativo.");

            usuarioDAL.createUsuario(usuario.Trim(), contrasena.Trim(), intentos, nivelSeg, fechaRegistro);

        }

        public void edit(int id, string usuario, string contrasena, int intentos, double nivelSeg, DateTime fechaRegistro)
        {
            if (id <= 0)
                throw new Exception("Debe seleccionar un usuario del listado.");

            if (intentos < 0)
                throw new Exception("Intentos no puede ser negativo.");

            if (nivelSeg < 0)
                throw new Exception("Nivel de seguridad no puede ser negativo.");

            usuarioDAL.editUsuario(id, usuario.Trim(), contrasena.Trim(), intentos, nivelSeg, fechaRegistro);

        }

        public void delete(int id) {
            if (id <= 0)
                throw new Exception("Debe seleccionar un usuario del listado.");

            usuarioDAL.deleteUsuario(id);
        }

        public DataTable ver()
        {
            return usuarioDAL.viewUsuario();
        }

        

    }
}
