using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class BLLProducto
    {
        private DALProducto productoDAL = new DALProducto();

        public void Crear(string nombre, int cantidad)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Debe ingresar el nombre del producto.");

            if (cantidad < 0)
                throw new Exception("La cantidad no puede ser negativa.");

            productoDAL.CrearProducto(nombre.Trim(), cantidad);
        }

        public void Editar(int id, string nombre, int cantidad)
        {
            if (id <= 0)
                throw new Exception("Debe seleccionar un producto del listado.");

            

            if (cantidad < 0)
                throw new Exception("La cantidad no puede ser negativa.");

            productoDAL.EditarProducto(id, nombre.Trim(), cantidad);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new Exception("Debe seleccionar un producto del listado.");

            productoDAL.EliminarProducto(id);
        }

        public DataTable Ver()
        {
            return productoDAL.MostrarProductos();
        }
    }
}
