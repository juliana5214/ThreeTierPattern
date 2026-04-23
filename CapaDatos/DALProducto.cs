using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class DALProducto
    {
        private DALConexion conexion = new DALConexion();
        private SqlCommand comando = new SqlCommand();

        public void CrearProducto(string nombre, int cantidad)
        {
            comando.Connection = conexion.OpenConnection();
            comando.CommandText = "SP_INSERTAR_PRODUCTO";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();
            comando.Parameters.AddWithValue("@nombre", nombre);
            comando.Parameters.AddWithValue("@cantidad", cantidad);

            comando.ExecuteNonQuery();
            conexion.CloseConnection();
        }

        public void EditarProducto(int id, string nombre, int cantidad)
        {
            comando.Connection = conexion.OpenConnection();
            comando.CommandText = "SP_ACTUALIZAR_PRODUCTO";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();
            comando.Parameters.AddWithValue("@id", id);
            comando.Parameters.AddWithValue("@nombre", nombre);
            comando.Parameters.AddWithValue("@cantidad", cantidad);

            comando.ExecuteNonQuery();
            conexion.CloseConnection();
        }

        public void EliminarProducto(int id)
        {
            comando.Connection = conexion.OpenConnection();
            comando.CommandText = "SP_ELIMINAR_PRODUCTO";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Clear();
            comando.Parameters.AddWithValue("@id", id);

            comando.ExecuteNonQuery();
            conexion.CloseConnection();
        }

        public DataTable MostrarProductos()
        {
            DataTable tabla = new DataTable();

            comando.Connection = conexion.OpenConnection();
            comando.CommandText = "SP_SELECCIONAR_ALL_PRODUCTO";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Clear();

            SqlDataReader lector = comando.ExecuteReader();
            tabla.Load(lector);
            lector.Close();

            conexion.CloseConnection();
            return tabla;
        }
    }

}
