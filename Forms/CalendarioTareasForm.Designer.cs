namespace GimnasioAtlasGestionEmpleados.Forms
{
    partial class CalendarioTareasForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CalendarioTareasForm));
            panel1 = new Panel();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dtpHoraFin = new DateTimePicker();
            dtpHoraInicio = new DateTimePicker();
            dtpFecha = new DateTimePicker();
            txtTarea = new TextBox();
            cmbEmpleados = new ComboBox();
            panel2 = new Panel();
            btnExportarExcel = new Button();
            btnAgregarTarea = new Button();
            dgvTareas = new DataGridView();
            panel4 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTareas).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(58, 51, 24);
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(dtpFecha);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtTarea);
            panel1.Controls.Add(cmbEmpleados);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1093, 251);
            panel1.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Tahoma", 12F);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(94, 268);
            label5.Name = "label5";
            label5.Size = new Size(155, 24);
            label5.TabIndex = 9;
            label5.Text = "Final de la tarea\r\n";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Tahoma", 12F);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(88, 175);
            label4.Name = "label4";
            label4.Size = new Size(161, 24);
            label4.TabIndex = 8;
            label4.Text = "Inicio de la tarea";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Tahoma", 12F);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(563, 27);
            label3.Name = "label3";
            label3.Size = new Size(351, 24);
            label3.TabIndex = 7;
            label3.Text = "Escoger la fecha especifica de la tarea\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Tahoma", 12F);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(39, 156);
            label2.Name = "label2";
            label2.Size = new Size(503, 24);
            label2.TabIndex = 6;
            label2.Text = "Debe escribir la nota o tarea que realizara el empleado\r\n";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Tahoma", 12F);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(39, 46);
            label1.Name = "label1";
            label1.Size = new Size(311, 24);
            label1.TabIndex = 5;
            label1.Text = "Escoger a un empleado especifico";
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.CalendarFont = new Font("Tahoma", 10.8F);
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpHoraFin.Format = DateTimePickerFormat.Time;
            dtpHoraFin.Location = new Point(109, 305);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(116, 28);
            dtpHoraFin.TabIndex = 4;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CalendarFont = new Font("Tahoma", 10.8F);
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpHoraInicio.Format = DateTimePickerFormat.Time;
            dtpHoraInicio.Location = new Point(109, 216);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(116, 28);
            dtpHoraInicio.TabIndex = 3;
            // 
            // dtpFecha
            // 
            dtpFecha.CalendarFont = new Font("Tahoma", 10.8F);
            dtpFecha.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFecha.Location = new Point(563, 75);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(335, 28);
            dtpFecha.TabIndex = 2;
            // 
            // txtTarea
            // 
            txtTarea.BackColor = Color.FromArgb(214, 194, 120);
            txtTarea.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTarea.Location = new Point(39, 193);
            txtTarea.Name = "txtTarea";
            txtTarea.Size = new Size(491, 32);
            txtTarea.TabIndex = 1;
            // 
            // cmbEmpleados
            // 
            cmbEmpleados.BackColor = Color.FromArgb(214, 194, 120);
            cmbEmpleados.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbEmpleados.FormattingEnabled = true;
            cmbEmpleados.Location = new Point(39, 90);
            cmbEmpleados.Name = "cmbEmpleados";
            cmbEmpleados.Size = new Size(229, 32);
            cmbEmpleados.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.Controls.Add(label5);
            panel2.Controls.Add(btnExportarExcel);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(btnAgregarTarea);
            panel2.Controls.Add(dtpHoraFin);
            panel2.Controls.Add(dtpHoraInicio);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 251);
            panel2.Name = "panel2";
            panel2.Size = new Size(321, 418);
            panel2.TabIndex = 1;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.FlatAppearance.BorderColor = Color.Black;
            btnExportarExcel.FlatStyle = FlatStyle.Flat;
            btnExportarExcel.Font = new Font("Stencil", 13.8F);
            btnExportarExcel.ForeColor = SystemColors.ButtonFace;
            btnExportarExcel.Image = (Image)resources.GetObject("btnExportarExcel.Image");
            btnExportarExcel.Location = new Point(60, 93);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(208, 49);
            btnExportarExcel.TabIndex = 6;
            btnExportarExcel.Text = "Exportar en Excel";
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // btnAgregarTarea
            // 
            btnAgregarTarea.FlatAppearance.BorderColor = Color.Black;
            btnAgregarTarea.FlatStyle = FlatStyle.Flat;
            btnAgregarTarea.Font = new Font("Stencil", 13.8F);
            btnAgregarTarea.ForeColor = SystemColors.ButtonFace;
            btnAgregarTarea.Image = (Image)resources.GetObject("btnAgregarTarea.Image");
            btnAgregarTarea.Location = new Point(60, 28);
            btnAgregarTarea.Name = "btnAgregarTarea";
            btnAgregarTarea.Size = new Size(208, 41);
            btnAgregarTarea.TabIndex = 3;
            btnAgregarTarea.Text = "Agregar tarea";
            btnAgregarTarea.UseVisualStyleBackColor = true;
            btnAgregarTarea.Click += btnAgregarTarea_Click;
            // 
            // dgvTareas
            // 
            dgvTareas.BackgroundColor = Color.FromArgb(58, 51, 24);
            dgvTareas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTareas.Dock = DockStyle.Fill;
            dgvTareas.Location = new Point(321, 251);
            dgvTareas.Name = "dgvTareas";
            dgvTareas.RowHeadersWidth = 51;
            dgvTareas.Size = new Size(772, 418);
            dgvTareas.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.BackgroundImage = (Image)resources.GetObject("panel4.BackgroundImage");
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 669);
            panel4.Name = "panel4";
            panel4.Size = new Size(1093, 33);
            panel4.TabIndex = 4;
            // 
            // CalendarioTareasForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1093, 702);
            Controls.Add(dgvTareas);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel4);
            Name = "CalendarioTareasForm";
            Text = "CalendarioTareasForm";
            Load += CalendarioTareasForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTareas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private DateTimePicker dtpHoraFin;
        private DateTimePicker dtpHoraInicio;
        private DateTimePicker dtpFecha;
        private TextBox txtTarea;
        private ComboBox cmbEmpleados;
        private Button btnExportarExcel;
        private Button btnAgregarTarea;
        private DataGridView dgvTareas;
        private Panel panel4;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}