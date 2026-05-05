namespace GimnasioAtlasGestionEmpleados.Forms
{
    partial class AsistenciaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AsistenciaForm));
            panel1 = new Panel();
            lblEmpleado = new Label();
            cmbEmpleados = new ComboBox();
            panel2 = new Panel();
            btnExportarPDF = new Button();
            btnExportarExcel = new Button();
            btnRegisSalida = new Button();
            btnRegistrarEntrada = new Button();
            panel3 = new Panel();
            btnFiltrarFechas = new Button();
            calendarAsistencia = new MonthCalendar();
            dgvAsistencias = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAsistencias).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(btnFiltrarFechas);
            panel1.Controls.Add(lblEmpleado);
            panel1.Controls.Add(cmbEmpleados);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1093, 160);
            panel1.TabIndex = 0;
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.BackColor = Color.Transparent;
            lblEmpleado.Font = new Font("Tahoma", 13.8F);
            lblEmpleado.ForeColor = SystemColors.ButtonFace;
            lblEmpleado.Location = new Point(49, 35);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(247, 28);
            lblEmpleado.TabIndex = 1;
            lblEmpleado.Text = "Seleccione el empleado";
            // 
            // cmbEmpleados
            // 
            cmbEmpleados.BackColor = Color.FromArgb(214, 194, 120);
            cmbEmpleados.Font = new Font("Tahoma", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEmpleados.FormattingEnabled = true;
            cmbEmpleados.Location = new Point(49, 70);
            cmbEmpleados.Name = "cmbEmpleados";
            cmbEmpleados.Size = new Size(393, 30);
            cmbEmpleados.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.Controls.Add(btnExportarPDF);
            panel2.Controls.Add(btnExportarExcel);
            panel2.Controls.Add(btnRegisSalida);
            panel2.Controls.Add(btnRegistrarEntrada);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 532);
            panel2.Name = "panel2";
            panel2.Size = new Size(1093, 170);
            panel2.TabIndex = 1;
            // 
            // btnExportarPDF
            // 
            btnExportarPDF.FlatAppearance.BorderColor = Color.Black;
            btnExportarPDF.FlatStyle = FlatStyle.Flat;
            btnExportarPDF.Font = new Font("Tahoma", 10.8F, FontStyle.Bold);
            btnExportarPDF.ForeColor = SystemColors.ButtonFace;
            btnExportarPDF.Image = (Image)resources.GetObject("btnExportarPDF.Image");
            btnExportarPDF.Location = new Point(688, 49);
            btnExportarPDF.Name = "btnExportarPDF";
            btnExportarPDF.Size = new Size(202, 57);
            btnExportarPDF.TabIndex = 11;
            btnExportarPDF.Text = "Exportar en PDF";
            btnExportarPDF.UseVisualStyleBackColor = true;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.FlatAppearance.BorderColor = Color.Black;
            btnExportarExcel.FlatStyle = FlatStyle.Flat;
            btnExportarExcel.Font = new Font("Tahoma", 10.8F, FontStyle.Bold);
            btnExportarExcel.ForeColor = SystemColors.ButtonFace;
            btnExportarExcel.Image = (Image)resources.GetObject("btnExportarExcel.Image");
            btnExportarExcel.Location = new Point(480, 49);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(202, 57);
            btnExportarExcel.TabIndex = 10;
            btnExportarExcel.Text = "Exportar en Excel";
            btnExportarExcel.UseVisualStyleBackColor = true;
            // 
            // btnRegisSalida
            // 
            btnRegisSalida.BackColor = SystemColors.ControlDarkDark;
            btnRegisSalida.FlatAppearance.BorderColor = Color.Black;
            btnRegisSalida.FlatStyle = FlatStyle.Popup;
            btnRegisSalida.Font = new Font("Tahoma", 10.8F, FontStyle.Bold);
            btnRegisSalida.ForeColor = SystemColors.ButtonFace;
            btnRegisSalida.Image = (Image)resources.GetObject("btnRegisSalida.Image");
            btnRegisSalida.Location = new Point(257, 49);
            btnRegisSalida.Name = "btnRegisSalida";
            btnRegisSalida.Size = new Size(202, 57);
            btnRegisSalida.TabIndex = 9;
            btnRegisSalida.Text = "Marcar hora de salida";
            btnRegisSalida.UseVisualStyleBackColor = false;
            btnRegisSalida.Click += btnRegisSalida_Click;
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.BackColor = SystemColors.ControlDarkDark;
            btnRegistrarEntrada.FlatAppearance.BorderColor = Color.Black;
            btnRegistrarEntrada.FlatStyle = FlatStyle.Popup;
            btnRegistrarEntrada.Font = new Font("Tahoma", 10.8F, FontStyle.Bold);
            btnRegistrarEntrada.ForeColor = SystemColors.ButtonFace;
            btnRegistrarEntrada.Image = (Image)resources.GetObject("btnRegistrarEntrada.Image");
            btnRegistrarEntrada.Location = new Point(49, 49);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(202, 57);
            btnRegistrarEntrada.TabIndex = 6;
            btnRegistrarEntrada.Text = "Marcar hora de entrada";
            btnRegistrarEntrada.UseVisualStyleBackColor = false;
            btnRegistrarEntrada.Click += btnRegistrarEntrada_Click;
            // 
            // panel3
            // 
            panel3.BackgroundImage = (Image)resources.GetObject("panel3.BackgroundImage");
            panel3.Controls.Add(calendarAsistencia);
            panel3.Dock = DockStyle.Left;
            panel3.ForeColor = SystemColors.ControlText;
            panel3.Location = new Point(0, 160);
            panel3.Name = "panel3";
            panel3.Size = new Size(310, 372);
            panel3.TabIndex = 2;
            panel3.Paint += panel3_Paint;
            // 
            // btnFiltrarFechas
            // 
            btnFiltrarFechas.FlatAppearance.BorderColor = Color.Black;
            btnFiltrarFechas.FlatStyle = FlatStyle.Flat;
            btnFiltrarFechas.Font = new Font("Stencil", 10.2F);
            btnFiltrarFechas.ForeColor = SystemColors.ButtonFace;
            btnFiltrarFechas.Image = (Image)resources.GetObject("btnFiltrarFechas.Image");
            btnFiltrarFechas.Location = new Point(501, 46);
            btnFiltrarFechas.Name = "btnFiltrarFechas";
            btnFiltrarFechas.Size = new Size(240, 54);
            btnFiltrarFechas.TabIndex = 5;
            btnFiltrarFechas.Text = "Filtrar fecha";
            btnFiltrarFechas.UseVisualStyleBackColor = true;
            btnFiltrarFechas.Click += btnFiltrarFechas_Click;
            // 
            // calendarAsistencia
            // 
            calendarAsistencia.BackColor = SystemColors.Highlight;
            calendarAsistencia.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calendarAsistencia.Location = new Point(18, 22);
            calendarAsistencia.Name = "calendarAsistencia";
            calendarAsistencia.TabIndex = 4;
            // 
            // dgvAsistencias
            // 
            dgvAsistencias.BackgroundColor = Color.FromArgb(58, 51, 24);
            dgvAsistencias.CellBorderStyle = DataGridViewCellBorderStyle.Sunken;
            dgvAsistencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsistencias.Dock = DockStyle.Fill;
            dgvAsistencias.Location = new Point(310, 160);
            dgvAsistencias.Name = "dgvAsistencias";
            dgvAsistencias.RowHeadersWidth = 51;
            dgvAsistencias.Size = new Size(783, 372);
            dgvAsistencias.TabIndex = 4;
            dgvAsistencias.CellEndEdit += dgvAsistencias_CellEndEdit;
            dgvAsistencias.CellFormatting += dgvAsistencias_CellFormatting;
            // 
            // AsistenciaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1093, 702);
            Controls.Add(dgvAsistencias);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "AsistenciaForm";
            Text = "AsistenciaForm";
            Load += AsistenciaForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAsistencias).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel6;
        private Label lblEmpleado;
        private ComboBox cmbEmpleados;
        private Button btnFiltrarFechas;
        private MonthCalendar calendarAsistencia;
        private Button button2;
        private Button btnRegistrarEntrada;
        private DataGridView dgvAsistencias;
        private Button btnRegisSalida;
        private Button btnExportarPDF;
        private Button btnExportarExcel;
    }
}