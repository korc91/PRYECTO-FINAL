using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemaReparaciones.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ReparacionesDB"].ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Usuarios WHERE CorreoElectronico = @email", conn);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        this.Hide();
                        new frmMain().Show();
                    }
                    else
                    {
                        MessageBox.Show("Credenciales incorrectas");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}