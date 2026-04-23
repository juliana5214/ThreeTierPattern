using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class DALLogin
    {
        private DALConexion conexion = new DALConexion();
        SqlCommand comando = new SqlCommand();
        SqlDataReader dataReader;

        public bool iniciarSesion(string usuario, string contrasena)
        {
            bool existe = false;

            comando.Connection = conexion.OpenConnection();
            comando.CommandText = "SP_LOGIN_USUARIO";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@usuario", usuario);
            comando.Parameters.AddWithValue("@contrasena", contrasena);

            dataReader = comando.ExecuteReader();

            if (dataReader.HasRows)
            {
                existe = true;
            }

            dataReader.Close();
            comando.Parameters.Clear();
            conexion.CloseConnection();

            return existe;
        }
    }
}
