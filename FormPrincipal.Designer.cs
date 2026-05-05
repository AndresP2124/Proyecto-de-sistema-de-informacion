namespace GimnasioAtlasGestionEmpleados
{
    partial class FormPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            menuStrip1 = new MenuStrip();
            homeToolStripMenuItem = new ToolStripMenuItem();
            gestionDeEmpleadosToolStripMenuItem = new ToolStripMenuItem();
            asistenciaToolStripMenuItem = new ToolStripMenuItem();
            calendarioDeTareasToolStripMenuItem = new ToolStripMenuItem();
            pagoDeEmpleadosToolStripMenuItem = new ToolStripMenuItem();
            PanelContenedor = new Panel();
            panel1 = new Panel();
            menuStrip1.SuspendLayout();
            PanelContenedor.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.AutoSize = false;
            menuStrip1.BackColor = Color.FromArgb(214, 194, 120);
            menuStrip1.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { homeToolStripMenuItem, gestionDeEmpleadosToolStripMenuItem, asistenciaToolStripMenuItem, calendarioDeTareasToolStripMenuItem, pagoDeEmpleadosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(978, 48);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // homeToolStripMenuItem
            // 
            homeToolStripMenuItem.Image = (Image)resources.GetObject("homeToolStripMenuItem.Image");
            homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            homeToolStripMenuItem.Size = new Size(94, 44);
            homeToolStripMenuItem.Text = "Home";
            homeToolStripMenuItem.Click += homeToolStripMenuItem_Click;
            // 
            // gestionDeEmpleadosToolStripMenuItem
            // 
            gestionDeEmpleadosToolStripMenuItem.Image = (Image)resources.GetObject("gestionDeEmpleadosToolStripMenuItem.Image");
            gestionDeEmpleadosToolStripMenuItem.Name = "gestionDeEmpleadosToolStripMenuItem";
            gestionDeEmpleadosToolStripMenuItem.Size = new Size(234, 44);
            gestionDeEmpleadosToolStripMenuItem.Text = "Gestion de Empleados";
            gestionDeEmpleadosToolStripMenuItem.Click += gestionDeEmpleadosToolStripMenuItem_Click;
            // 
            // asistenciaToolStripMenuItem
            // 
            asistenciaToolStripMenuItem.Image = (Image)resources.GetObject("asistenciaToolStripMenuItem.Image");
            asistenciaToolStripMenuItem.Name = "asistenciaToolStripMenuItem";
            asistenciaToolStripMenuItem.Size = new Size(136, 44);
            asistenciaToolStripMenuItem.Text = "Asistencia ";
            asistenciaToolStripMenuItem.Click += asistenciaToolStripMenuItem_Click;
            // 
            // calendarioDeTareasToolStripMenuItem
            // 
            calendarioDeTareasToolStripMenuItem.Image = (Image)resources.GetObject("calendarioDeTareasToolStripMenuItem.Image");
            calendarioDeTareasToolStripMenuItem.Name = "calendarioDeTareasToolStripMenuItem";
            calendarioDeTareasToolStripMenuItem.Size = new Size(222, 44);
            calendarioDeTareasToolStripMenuItem.Text = "Calendario de Tareas";
            calendarioDeTareasToolStripMenuItem.Click += calendarioDeTareasToolStripMenuItem_Click;
            // 
            // pagoDeEmpleadosToolStripMenuItem
            // 
            pagoDeEmpleadosToolStripMenuItem.Image = (Image)resources.GetObject("pagoDeEmpleadosToolStripMenuItem.Image");
            pagoDeEmpleadosToolStripMenuItem.Name = "pagoDeEmpleadosToolStripMenuItem";
            pagoDeEmpleadosToolStripMenuItem.Size = new Size(211, 44);
            pagoDeEmpleadosToolStripMenuItem.Text = "Pago de empleados";
            pagoDeEmpleadosToolStripMenuItem.Click += pagoDeEmpleadosToolStripMenuItem_Click;
            // 
            // PanelContenedor
            // 
            PanelContenedor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            PanelContenedor.BackColor = Color.Transparent;
            PanelContenedor.Controls.Add(panel1);
            PanelContenedor.Dock = DockStyle.Fill;
            PanelContenedor.Location = new Point(0, 48);
            PanelContenedor.Name = "PanelContenedor";
            PanelContenedor.Size = new Size(978, 601);
            PanelContenedor.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Location = new Point(296, 138);
            panel1.Name = "panel1";
            panel1.Size = new Size(359, 302);
            panel1.TabIndex = 0;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(15F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 649);
            Controls.Add(PanelContenedor);
            Controls.Add(menuStrip1);
            Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(6, 4, 6, 4);
            Name = "FormPrincipal";
            Text = "Gestion de Empleados Atlas Gym";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            PanelContenedor.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem gestionDeEmpleadosToolStripMenuItem;
        private ToolStripMenuItem asistenciaToolStripMenuItem;
        private ToolStripMenuItem calendarioDeTareasToolStripMenuItem;
        private ToolStripMenuItem pagoDeEmpleadosToolStripMenuItem;
        private Panel PanelContenedor;
        private ToolStripMenuItem homeToolStripMenuItem;
        private Panel panel1;
    }
}
