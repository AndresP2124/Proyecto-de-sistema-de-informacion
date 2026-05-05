namespace GimnasioAtlasGestionEmpleados
{
    partial class EmpleadoForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmpleadoForm));
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panel1 = new Panel();
            btnEliminar = new Button();
            lblPrimerNombre = new Label();
            btnLimpiar = new Button();
            btnEditar = new Button();
            dtpFechaIngreso = new DateTimePicker();
            cmbSexo = new ComboBox();
            label1 = new Label();
            nudPago = new NumericUpDown();
            txtPrimerNombre = new TextBox();
            btnAgregar = new Button();
            txtSegundoNombre = new TextBox();
            label11 = new Label();
            txtPrimerApellido = new TextBox();
            label7 = new Label();
            txtSegundoApellido = new TextBox();
            label9 = new Label();
            label4 = new Label();
            label3 = new Label();
            dgvEmpleados = new DataGridView();
            groupBox1 = new GroupBox();
            txtBuscar = new TextBox();
            label12 = new Label();
            tlpMain = new TableLayoutPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPago).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
            groupBox1.SuspendLayout();
            tlpMain.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(btnEliminar);
            panel1.Controls.Add(lblPrimerNombre);
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(btnEditar);
            panel1.Controls.Add(dtpFechaIngreso);
            panel1.Controls.Add(cmbSexo);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(nudPago);
            panel1.Controls.Add(txtPrimerNombre);
            panel1.Controls.Add(btnAgregar);
            panel1.Controls.Add(txtSegundoNombre);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(txtPrimerApellido);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtSegundoApellido);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Fill;
            panel1.ForeColor = SystemColors.ActiveCaptionText;
            panel1.Location = new Point(3, 397);
            panel1.Name = "panel1";
            panel1.Size = new Size(1092, 388);
            panel1.TabIndex = 4;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.Control;
            btnEliminar.FlatAppearance.BorderColor = Color.Black;
            btnEliminar.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            btnEliminar.ForeColor = SystemColors.ButtonFace;
            btnEliminar.Image = (Image)resources.GetObject("btnEliminar.Image");
            btnEliminar.Location = new Point(669, 237);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(128, 41);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblPrimerNombre
            // 
            lblPrimerNombre.AutoSize = true;
            lblPrimerNombre.BackColor = Color.Transparent;
            lblPrimerNombre.Font = new Font("Tahoma", 10.8F);
            lblPrimerNombre.ForeColor = SystemColors.ButtonFace;
            lblPrimerNombre.Location = new Point(37, 49);
            lblPrimerNombre.Name = "lblPrimerNombre";
            lblPrimerNombre.Size = new Size(128, 22);
            lblPrimerNombre.TabIndex = 0;
            lblPrimerNombre.Text = "Primer Nombre";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = SystemColors.Control;
            btnLimpiar.FlatAppearance.BorderColor = Color.Black;
            btnLimpiar.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            btnLimpiar.ForeColor = SystemColors.ButtonFace;
            btnLimpiar.Image = (Image)resources.GetObject("btnLimpiar.Image");
            btnLimpiar.Location = new Point(819, 59);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(128, 41);
            btnLimpiar.TabIndex = 4;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = SystemColors.Control;
            btnEditar.FlatAppearance.BorderColor = Color.Black;
            btnEditar.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            btnEditar.ForeColor = SystemColors.ButtonFace;
            btnEditar.Image = (Image)resources.GetObject("btnEditar.Image");
            btnEditar.Location = new Point(744, 171);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(128, 41);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // dtpFechaIngreso
            // 
            dtpFechaIngreso.CalendarMonthBackground = SystemColors.HighlightText;
            dtpFechaIngreso.Font = new Font("Tahoma", 12F);
            dtpFechaIngreso.Location = new Point(237, 245);
            dtpFechaIngreso.Name = "dtpFechaIngreso";
            dtpFechaIngreso.Size = new Size(226, 32);
            dtpFechaIngreso.TabIndex = 20;
            // 
            // cmbSexo
            // 
            cmbSexo.BackColor = Color.FromArgb(214, 194, 120);
            cmbSexo.Font = new Font("Tahoma", 12F);
            cmbSexo.FormattingEnabled = true;
            cmbSexo.Location = new Point(627, 94);
            cmbSexo.Name = "cmbSexo";
            cmbSexo.Size = new Size(151, 32);
            cmbSexo.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Tahoma", 10.8F);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(37, 90);
            label1.Name = "label1";
            label1.Size = new Size(147, 22);
            label1.TabIndex = 1;
            label1.Text = "Segundo Nombre";
            // 
            // nudPago
            // 
            nudPago.BackColor = Color.FromArgb(214, 194, 120);
            nudPago.Font = new Font("Tahoma", 12F);
            nudPago.Location = new Point(627, 45);
            nudPago.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            nudPago.Name = "nudPago";
            nudPago.Size = new Size(150, 32);
            nudPago.TabIndex = 19;
            // 
            // txtPrimerNombre
            // 
            txtPrimerNombre.BackColor = Color.FromArgb(214, 194, 120);
            txtPrimerNombre.BorderStyle = BorderStyle.None;
            txtPrimerNombre.Font = new Font("Tahoma", 12F);
            txtPrimerNombre.Location = new Point(237, 46);
            txtPrimerNombre.Name = "txtPrimerNombre";
            txtPrimerNombre.Size = new Size(275, 25);
            txtPrimerNombre.TabIndex = 4;
            txtPrimerNombre.Text = "Cesar";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = SystemColors.Control;
            btnAgregar.FlatAppearance.BorderColor = Color.Black;
            btnAgregar.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            btnAgregar.ForeColor = SystemColors.ButtonFace;
            btnAgregar.Image = (Image)resources.GetObject("btnAgregar.Image");
            btnAgregar.Location = new Point(586, 174);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(128, 41);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtSegundoNombre
            // 
            txtSegundoNombre.BackColor = Color.FromArgb(214, 194, 120);
            txtSegundoNombre.BorderStyle = BorderStyle.None;
            txtSegundoNombre.Font = new Font("Tahoma", 12F);
            txtSegundoNombre.Location = new Point(237, 90);
            txtSegundoNombre.Name = "txtSegundoNombre";
            txtSegundoNombre.Size = new Size(275, 25);
            txtSegundoNombre.TabIndex = 5;
            txtSegundoNombre.Text = "Andres";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Tahoma", 10.8F);
            label11.ForeColor = SystemColors.ButtonHighlight;
            label11.Location = new Point(558, 94);
            label11.Name = "label11";
            label11.Size = new Size(48, 22);
            label11.TabIndex = 16;
            label11.Text = "Sexo";
            // 
            // txtPrimerApellido
            // 
            txtPrimerApellido.BackColor = Color.FromArgb(214, 194, 120);
            txtPrimerApellido.BorderStyle = BorderStyle.None;
            txtPrimerApellido.Font = new Font("Tahoma", 12F);
            txtPrimerApellido.Location = new Point(237, 136);
            txtPrimerApellido.Name = "txtPrimerApellido";
            txtPrimerApellido.Size = new Size(275, 25);
            txtPrimerApellido.TabIndex = 6;
            txtPrimerApellido.Text = "Pereira";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Tahoma", 10.8F);
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(557, 50);
            label7.Name = "label7";
            label7.Size = new Size(49, 22);
            label7.TabIndex = 12;
            label7.Text = "Pago";
            // 
            // txtSegundoApellido
            // 
            txtSegundoApellido.BackColor = Color.FromArgb(214, 194, 120);
            txtSegundoApellido.BorderStyle = BorderStyle.None;
            txtSegundoApellido.Font = new Font("Tahoma", 12F);
            txtSegundoApellido.Location = new Point(237, 189);
            txtSegundoApellido.Name = "txtSegundoApellido";
            txtSegundoApellido.Size = new Size(275, 25);
            txtSegundoApellido.TabIndex = 7;
            txtSegundoApellido.Text = "Aguinaga";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Tahoma", 10.8F);
            label9.ForeColor = SystemColors.ButtonFace;
            label9.Location = new Point(37, 253);
            label9.Name = "label9";
            label9.Size = new Size(121, 22);
            label9.TabIndex = 14;
            label9.Text = "Ingreso Fecha";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Tahoma", 10.8F);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(37, 139);
            label4.Name = "label4";
            label4.Size = new Size(128, 22);
            label4.TabIndex = 2;
            label4.Text = "Primer Apellido";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Tahoma", 10.8F);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(37, 189);
            label3.Name = "label3";
            label3.Size = new Size(147, 22);
            label3.TabIndex = 3;
            label3.Text = "Segundo Apellido";
            // 
            // dgvEmpleados
            // 
            dgvEmpleados.BackgroundColor = Color.FromArgb(58, 51, 24);
            dgvEmpleados.BorderStyle = BorderStyle.Fixed3D;
            dgvEmpleados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpleados.ImeMode = ImeMode.NoControl;
            dgvEmpleados.Location = new Point(61, 82);
            dgvEmpleados.Name = "dgvEmpleados";
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvEmpleados.RowHeadersWidth = 51;
            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.Size = new Size(995, 257);
            dgvEmpleados.TabIndex = 0;
            dgvEmpleados.CellContentClick += dgvEmpleados_CellContentClick;
            dgvEmpleados.SelectionChanged += dgvEmpleados_SelectionChanged;
            // 
            // groupBox1
            // 
            groupBox1.BackgroundImage = (Image)resources.GetObject("groupBox1.BackgroundImage");
            groupBox1.Controls.Add(dgvEmpleados);
            groupBox1.Controls.Add(txtBuscar);
            groupBox1.Controls.Add(label12);
            groupBox1.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.ButtonFace;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1092, 388);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Busqueda";
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = Color.FromArgb(214, 194, 120);
            txtBuscar.Location = new Point(137, 36);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(697, 31);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            txtBuscar.KeyUp += txtBuscar_KeyUp;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Location = new Point(37, 39);
            label12.Name = "label12";
            label12.Size = new Size(86, 24);
            label12.TabIndex = 0;
            label12.Text = "Buscar";
            // 
            // tlpMain
            // 
            tlpMain.BackgroundImage = (Image)resources.GetObject("tlpMain.BackgroundImage");
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle());
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(groupBox1, 1, 0);
            tlpMain.Controls.Add(panel1, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpMain.Size = new Size(1093, 788);
            tlpMain.TabIndex = 0;
            // 
            // EmpleadoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1093, 788);
            Controls.Add(tlpMain);
            Name = "EmpleadoForm";
            Text = "Gestion de empleados";
            Load += EmpleadoForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPago).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tlpMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Panel panel1;
        private Button btnEliminar;
        private Label lblPrimerNombre;
        private Button btnLimpiar;
        private Button btnEditar;
        private DateTimePicker dtpFechaIngreso;
        private ComboBox cmbSexo;
        private Label label1;
        private NumericUpDown nudPago;
        private TextBox txtPrimerNombre;
        private Button btnAgregar;
        private TextBox txtSegundoNombre;
        private Label label11;
        private TextBox txtPrimerApellido;
        private Label label7;
        private TextBox txtSegundoApellido;
        private Label label9;
        private Label label4;
        private Label label3;
        private DataGridView dgvEmpleados;
        private GroupBox groupBox1;
        private TextBox txtBuscar;
        private Label label12;
        private TableLayoutPanel tlpMain;
    }
}