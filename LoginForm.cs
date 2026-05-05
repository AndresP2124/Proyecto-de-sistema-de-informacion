using ClosedXML.Excel;
using GimnasioAtlasGestionEmpleados.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GimnasioAtlasGestionEmpleados
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            lblError.Text = "";
            this.AcceptButton = btnLogin; // Enter = login
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Validación de usuario y contraseña
            if (usuario == "AdminAtlas" && password == "EmpleadoAtlas")
            {
                // Abrir el FormPrincipal
                FormPrincipal principal = new FormPrincipal();
                this.Hide(); // Oculta el login
                principal.ShowDialog(); // Abre el principal
                this.Close(); // Cierra el login cuando se cierre el principal
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
