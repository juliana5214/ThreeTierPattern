using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentación
{
    public partial class Producto : Form
    {
        private BLLProducto productoBLL = new BLLProducto();
        private int idProducto = 0;
        public Producto()
        {
            InitializeComponent();
        }

        private void Producto_Load(object sender, EventArgs e)
        {
            panelContenedor.Left = (this.ClientSize.Width - panelContenedor.Width) / 2;
            panelContenedor.Top = (this.ClientSize.Height - panelContenedor.Height) / 2;

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CargarProductos();
            LimpiarCampos();
        }

        private void CargarProductos()
        {
            dataGridView1.DataSource = productoBLL.Ver();
        }

        private void LimpiarCampos()
        {
            idProducto = 0;
            txtNombre.Clear();
            txtCantidad.Clear();
            txtNombre.Focus();
        }

        private int ObtenerCantidad()
        {
            int cantidad;
            if (!int.TryParse(txtCantidad.Text.Trim(), out cantidad))
                throw new Exception("La cantidad debe ser numérica.");

            return cantidad;
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtCantidad.Text))
                {
                    MessageBox.Show("Debe completar todos los campos.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                productoBLL.Crear(
                    txtNombre.Text,
                    ObtenerCantidad()
                );

                MessageBox.Show("Producto guardado correctamente.",
                                "Guardar",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                CargarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idProducto == 0)
                {
                    MessageBox.Show("Debe seleccionar un producto en el DataGridView.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Desea eliminar este producto?",
                    "Eliminar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    productoBLL.Eliminar(idProducto);

                    MessageBox.Show("Producto eliminado correctamente.",
                                    "Eliminar",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    CargarProductos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idProducto == 0)
                {
                    MessageBox.Show("Debe seleccionar un producto en el DataGridView.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                productoBLL.Editar(
                    idProducto,
                    txtNombre.Text,
                    ObtenerCantidad()
                );

                MessageBox.Show("Producto editado correctamente.",
                                "Editar",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                CargarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idProducto = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

            txtNombre.Text = dataGridView1.CurrentRow.Cells["nombre"].Value.ToString();
            txtCantidad.Text = dataGridView1.CurrentRow.Cells["cantidad"].Value.ToString();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
