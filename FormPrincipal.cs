using GimnasioAtlasGestionEmpleados.Forms;

namespace GimnasioAtlasGestionEmpleados
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        private Form formularioActivo = null;

        private void AbrirFormularioEnPanel(Form formularioHijo)
        {
            // Cierra el formulario anterior si existe
            if (formularioActivo != null)
                formularioActivo.Close();

            // Configura el nuevo formulario hijo
            formularioActivo = formularioHijo;
            formularioHijo.TopLevel = false; // importante: no es un formulario de nivel superior
            formularioHijo.FormBorderStyle = FormBorderStyle.None; // sin bordes ni barra
            formularioHijo.Dock = DockStyle.Fill; // ocupa todo el panel

            // Limpia y carga el formulario dentro del panel
            PanelContenedor.Controls.Clear();
            PanelContenedor.Controls.Add(formularioHijo);
            PanelContenedor.Tag = formularioHijo;

            formularioHijo.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var screen = Screen.FromControl(this).WorkingArea;
            if (this.Width > screen.Width || this.Height > screen.Height)
            {
                this.Width = Math.Min(this.Width, screen.Width - 20);
                this.Height = Math.Min(this.Height, screen.Height - 20);
            }
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void gestionDeEmpleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var login = new LoginRestrictivoForm())
            {
                if (login.ShowDialog() == DialogResult.OK && login.AccesoConcedido)
                {
                    AbrirFormularioEnPanel(new EmpleadoForm());
                }
                else
                {
                    MessageBox.Show("Acceso denegado.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new home());
        }

        private void asistenciaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new AsistenciaForm());
        }

        private void calendarioDeTareasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new CalendarioTareasForm());
        }

        private void pagoDeEmpleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var login = new LoginRestrictivoForm())
            {
                if (login.ShowDialog() == DialogResult.OK && login.AccesoConcedido)
                {
                    AbrirFormularioEnPanel(new NominaForm());
                }
                else
                {
                    MessageBox.Show("Acceso denegado.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
