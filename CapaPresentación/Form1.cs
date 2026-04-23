using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentación
{
    public partial class Form1 : Form
    {
        private BLLUsuario usuarioBLL = new BLLUsuario();
        private int idUsuario = 0;
        private DateTime fechaRegistroOriginal;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MostrarUsuarios();
            LimpiarCampos();

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            txtContrasena.UseSystemPasswordChar = true;

            txtFechaRegistro.ReadOnly = true;
            txtFechaRegistro.Text = DateTime.Now.ToString("yyyy-MM-dd");

            panelContenedor.Left = (this.ClientSize.Width - panelContenedor.Width) / 2;
            panelContenedor.Top = (this.ClientSize.Height - panelContenedor.Height) / 2;
        }

        private void MostrarUsuarios()
        {
            dataGridView1.DataSource = usuarioBLL.ver();
        }

        private void LimpiarCampos()
        {
            idUsuario = 0;
            fechaRegistroOriginal = DateTime.Now;

            txtUsuario.Clear();
            txtContrasena.Clear();
            txtIntentos.Clear();
            txtNivelSeg.Clear();

            txtFechaRegistro.Text = DateTime.Now.ToString("yyyy-MM-dd");

            txtUsuario.Focus();
        }


        private int ObtenerIntentos()
        {
            int intentos;
            if (!int.TryParse(txtIntentos.Text.Trim(), out intentos))
                throw new Exception("El campo intentos debe ser numérico.");

            return intentos;
        }

        private double ObtenerNivelSeg()
        {
            double nivelSeg;
            if (!double.TryParse(txtNivelSeg.Text.Trim(), out nivelSeg))
                throw new Exception("El campo nivel de seguridad debe ser numérico.");

            return nivelSeg;
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try {
                usuarioBLL.create(
                    txtUsuario.Text,
                    txtContrasena.Text,
                    ObtenerIntentos(),
                    ObtenerNivelSeg(),
                    DateTime.Now
                );

                MessageBox.Show("Usuario guardado correctamente.",
                    "Guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                
                MostrarUsuarios();
                LimpiarCampos();
            }
            catch(Exception ex){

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
                if (idUsuario == 0)
                {
                    MessageBox.Show("Debe seleccionar un usuario.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                usuarioBLL.edit(
                    idUsuario,
                    txtUsuario.Text,
                    txtContrasena.Text,
                    ObtenerIntentos(),
                    ObtenerNivelSeg(),
                    fechaRegistroOriginal
                );

                MessageBox.Show("Usuario editado correctamente.",
                    "Editar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MostrarUsuarios();
                LimpiarCampos();
            }
            catch (Exception ex) {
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
                if (idUsuario == 0)
                {
                    MessageBox.Show("Debe seleccionar un registro en el DataGridView.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Desea eliminar este usuario?",
                    "Eliminar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    usuarioBLL.delete(idUsuario);

                    MessageBox.Show("Usuario eliminado correctamente.",
                        "Eliminar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    MostrarUsuarios();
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    idUsuario = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);
                    txtUsuario.Text = dataGridView1.Rows[e.RowIndex].Cells["usuario"].Value.ToString();
                    txtContrasena.Text = dataGridView1.Rows[e.RowIndex].Cells["contrasena"].Value.ToString();
                    txtIntentos.Text = dataGridView1.Rows[e.RowIndex].Cells["intentos"].Value.ToString();
                    txtNivelSeg.Text = dataGridView1.Rows[e.RowIndex].Cells["nivelSeg"].Value.ToString();

                    fechaRegistroOriginal = Convert.ToDateTime(
                        dataGridView1.Rows[e.RowIndex].Cells["fechaReg"].Value
                    );

                    txtFechaRegistro.Text = fechaRegistroOriginal.ToString("yyyy-MM-dd");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Seleccionar",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }
    }
}
