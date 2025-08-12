using System;
using System.Windows.Forms;

namespace SistemaReparaciones.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmUsuarios().Show();
        }

        private void equiposToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmEquipos().Show();
        }

        private void técnicosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmTecnicos().Show();
        }

        private void reparacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmReparaciones().Show();
        }
    }
}