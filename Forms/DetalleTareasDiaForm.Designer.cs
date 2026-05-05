namespace GimnasioAtlasGestionEmpleados.Forms
{
    partial class DetalleTareasDiaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DetalleTareasDiaForm));
            btnMarcarCompleta = new Button();
            lblTitulo = new Label();
            dgvTareas = new DataGridView();
            btnEliminar = new Button();
            btnCerrar = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvTareas).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnMarcarCompleta
            // 
            btnMarcarCompleta.BackgroundImage = (Image)resources.GetObject("btnMarcarCompleta.BackgroundImage");
            btnMarcarCompleta.Font = new Font("Stencil", 12F);
            btnMarcarCompleta.ForeColor = SystemColors.ButtonFace;
            btnMarcarCompleta.Location = new Point(53, 28);
            btnMarcarCompleta.Name = "btnMarcarCompleta";
            btnMarcarCompleta.Size = new Size(204, 77);
            btnMarcarCompleta.TabIndex = 0;
            btnMarcarCompleta.Text = "Tarea Realizada";
            btnMarcarCompleta.UseVisualStyleBackColor = true;
            btnMarcarCompleta.Click += btnMarcarCompleta_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ControlLightLight;
            lblTitulo.Location = new Point(53, 163);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(0, 28);
            lblTitulo.TabIndex = 1;
            // 
            // dgvTareas
            // 
            dgvTareas.BackgroundColor = Color.FromArgb(214, 194, 120);
            dgvTareas.BorderStyle = BorderStyle.None;
            dgvTareas.CellBorderStyle = DataGridViewCellBorderStyle.SunkenVertical;
            dgvTareas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTareas.Location = new Point(69, 271);
            dgvTareas.Name = "dgvTareas";
            dgvTareas.ReadOnly = true;
            dgvTareas.RowHeadersWidth = 51;
            dgvTareas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTareas.Size = new Size(791, 339);
            dgvTareas.TabIndex = 2;
            // 
            // btnEliminar
            // 
            btnEliminar.BackgroundImage = (Image)resources.GetObject("btnEliminar.BackgroundImage");
            btnEliminar.Font = new Font("Stencil", 12F);
            btnEliminar.ForeColor = SystemColors.ButtonFace;
            btnEliminar.Location = new Point(323, 28);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(204, 77);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar Tarea";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackgroundImage = (Image)resources.GetObject("btnCerrar.BackgroundImage");
            btnCerrar.Font = new Font("Stencil", 12F);
            btnCerrar.ForeColor = SystemColors.ButtonFace;
            btnCerrar.Location = new Point(739, 28);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(204, 77);
            btnCerrar.TabIndex = 4;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(btnMarcarCompleta);
            panel1.Controls.Add(btnCerrar);
            panel1.Controls.Add(btnEliminar);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(979, 125);
            panel1.TabIndex = 5;
            // 
            // DetalleTareasDiaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(979, 641);
            Controls.Add(panel1);
            Controls.Add(dgvTareas);
            Controls.Add(lblTitulo);
            MinimizeBox = false;
            Name = "DetalleTareasDiaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DetalleTareasDiaForm";
            Load += DetalleTareasDiaForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTareas).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnMarcarCompleta;
        private Label lblTitulo;
        private DataGridView dgvTareas;
        private Button btnEliminar;
        private Button btnCerrar;
        private Panel panel1;
    }
}