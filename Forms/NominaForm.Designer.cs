namespace GimnasioAtlasGestionEmpleados.Forms
{
    partial class NominaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NominaForm));
            panel1 = new Panel();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtMotivoBono = new TextBox();
            nudBono = new NumericUpDown();
            btnExportarPDF = new Button();
            btnCalcular = new Button();
            dtpHasta = new DateTimePicker();
            dtpDesde = new DateTimePicker();
            label1 = new Label();
            cmbEmpleado = new ComboBox();
            lblResultado = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBono).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtMotivoBono);
            panel1.Controls.Add(nudBono);
            panel1.Controls.Add(btnExportarPDF);
            panel1.Controls.Add(btnCalcular);
            panel1.Controls.Add(dtpHasta);
            panel1.Controls.Add(dtpDesde);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cmbEmpleado);
            panel1.Dock = DockStyle.Top;
            panel1.Font = new Font("Tahoma", 10.8F);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(982, 356);
            panel1.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Tahoma", 10.8F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(71, 301);
            label5.Name = "label5";
            label5.Size = new Size(152, 22);
            label5.TabIndex = 11;
            label5.Text = "Motivo del bono";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Tahoma", 10.8F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(71, 228);
            label4.Name = "label4";
            label4.Size = new Size(232, 22);
            label4.TabIndex = 10;
            label4.Text = "Cantidad de bonificacion";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Tahoma", 10.8F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(68, 164);
            label3.Name = "label3";
            label3.Size = new Size(109, 22);
            label3.TabIndex = 9;
            label3.Text = "Fecha final";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Tahoma", 10.8F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(68, 103);
            label2.Name = "label2";
            label2.Size = new Size(122, 22);
            label2.TabIndex = 8;
            label2.Text = "Fecha inicial";
            // 
            // txtMotivoBono
            // 
            txtMotivoBono.BackColor = Color.FromArgb(214, 194, 120);
            txtMotivoBono.Font = new Font("Tahoma", 10.8F);
            txtMotivoBono.Location = new Point(329, 296);
            txtMotivoBono.Name = "txtMotivoBono";
            txtMotivoBono.Size = new Size(254, 29);
            txtMotivoBono.TabIndex = 7;
            // 
            // nudBono
            // 
            nudBono.BackColor = Color.FromArgb(214, 194, 120);
            nudBono.Font = new Font("Tahoma", 10.8F);
            nudBono.Location = new Point(329, 228);
            nudBono.Name = "nudBono";
            nudBono.Size = new Size(254, 29);
            nudBono.TabIndex = 6;
            // 
            // btnExportarPDF
            // 
            btnExportarPDF.BackgroundImage = (Image)resources.GetObject("btnExportarPDF.BackgroundImage");
            btnExportarPDF.Font = new Font("Stencil", 10.2F);
            btnExportarPDF.ForeColor = SystemColors.ButtonFace;
            btnExportarPDF.Location = new Point(699, 150);
            btnExportarPDF.Name = "btnExportarPDF";
            btnExportarPDF.Size = new Size(233, 59);
            btnExportarPDF.TabIndex = 5;
            btnExportarPDF.Text = "Exportar en pdf";
            btnExportarPDF.UseVisualStyleBackColor = true;
            btnExportarPDF.Click += btnExportarPDF_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.BackgroundImage = (Image)resources.GetObject("btnCalcular.BackgroundImage");
            btnCalcular.Font = new Font("Stencil", 10.2F);
            btnCalcular.ForeColor = SystemColors.ButtonFace;
            btnCalcular.Location = new Point(699, 57);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(233, 59);
            btnCalcular.TabIndex = 4;
            btnCalcular.Text = "Calcular Pago del empleado";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // dtpHasta
            // 
            dtpHasta.Font = new Font("Tahoma", 10.8F);
            dtpHasta.Location = new Point(269, 157);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(356, 29);
            dtpHasta.TabIndex = 3;
            // 
            // dtpDesde
            // 
            dtpDesde.Font = new Font("Tahoma", 10.8F);
            dtpDesde.Location = new Point(269, 96);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(356, 29);
            dtpDesde.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Tahoma", 10.8F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(68, 29);
            label1.Name = "label1";
            label1.Size = new Size(185, 22);
            label1.TabIndex = 1;
            label1.Text = "Escoger al personal";
            // 
            // cmbEmpleado
            // 
            cmbEmpleado.BackColor = Color.FromArgb(214, 194, 120);
            cmbEmpleado.Font = new Font("Tahoma", 10.8F);
            cmbEmpleado.FormattingEnabled = true;
            cmbEmpleado.Location = new Point(269, 26);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new Size(356, 30);
            cmbEmpleado.TabIndex = 0;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(31, 375);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(71, 18);
            lblResultado.TabIndex = 12;
            lblResultado.Text = "Resultado";
            // 
            // NominaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(214, 194, 120);
            ClientSize = new Size(982, 669);
            Controls.Add(lblResultado);
            Controls.Add(panel1);
            Name = "NominaForm";
            Text = "NominaForm";
            Load += NominaForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBono).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private DateTimePicker dtpHasta;
        private DateTimePicker dtpDesde;
        private Label label1;
        private ComboBox cmbEmpleado;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtMotivoBono;
        private NumericUpDown nudBono;
        private Button btnExportarPDF;
        private Button btnCalcular;
        private Label lblResultado;
    }
}