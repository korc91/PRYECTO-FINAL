using System;
using System.Data;
using System.Windows.Forms;
using SistemaReparaciones.Models;

namespace SistemaReparaciones.Forms
{
    public partial class frmUsuarios : Form
    {
        public frmUsuarios()
        {
            InitializeComponent();
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            dgvUsuarios.DataSource = Usuario.ObtenerTodos();
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario nuevo = new Usuario
                {
                    Nombre = txtNombre.Text,
                    CorreoElectronico = txtCorreo.Text,
                    Telefono = txtTelefono.Text
                };

                nuevo.Insertar();
                MessageBox.Show("Usuario agregado correctamente");
                LimpiarCampos();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar usuario: {ex.Message}");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["UsuarioID"].Value);
                Usuario actualizar = new Usuario
                {
                    UsuarioID = id,
                    Nombre = txtNombre.Text,
                    CorreoElectronico = txtCorreo.Text,
                    Telefono = txtTelefono.Text
                };

                actualizar.Actualizar();
                MessageBox.Show("Usuario actualizado correctamente");
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar usuario: {ex.Message}");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["UsuarioID"].Value);
                if (MessageBox.Show("¿Está seguro de eliminar este usuario?", "Confirmar",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Usuario.Eliminar(id);
                    MessageBox.Show("Usuario eliminado correctamente");
                    CargarUsuarios();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar usuario: {ex.Message}");
            }
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvUsuarios.SelectedRows[0];
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtCorreo.Text = row.Cells["CorreoElectronico"].Value.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value.ToString();
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
        }
    }
}