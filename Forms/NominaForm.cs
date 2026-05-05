using Gimnasio.GestionEmpleados.Data.Repositorios;
using GimnasioAtlasGestionEmpleados.Data.Repositorios;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GimnasioAtlasGestionEmpleados.Forms
{
    public partial class NominaForm : Form
    {
        private readonly EmpleadoRepository _empleadoRepo = new EmpleadoRepository();
        private readonly AsistenciaRepository _asistenciaRepo = new AsistenciaRepository();

        public NominaForm()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            CargarEmpleados();
            dtpDesde.Value = DateTime.Today.AddDays(-7);
            dtpHasta.Value = DateTime.Today;
            nudBono.DecimalPlaces = 2;
            nudBono.Increment = 10;
            nudBono.Maximum = 10000;
        }

        private void CargarEmpleados()
        {
            var empleados = _empleadoRepo.GetAll();
            cmbEmpleado.DataSource = empleados;
            cmbEmpleado.DisplayMember = "NombreCompleto";
            cmbEmpleado.ValueMember = "IdEmpleado";
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (cmbEmpleado.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un empleado.");
                return;
            }

            if (dtpDesde.Value > dtpHasta.Value)
            {
                MessageBox.Show("La fecha 'desde' no puede ser mayor que 'hasta'.");
                return;
            }

            int idEmpleado = (int)cmbEmpleado.SelectedValue;
            var empleado = _empleadoRepo.GetById(idEmpleado);
            var desde = dtpDesde.Value.Date;
            var hasta = dtpHasta.Value.Date;

            var asistencias = _asistenciaRepo.GetByDateRange(desde, hasta)
                .Where(a => a.IdEmpleado == idEmpleado)
                .ToList();

            double totalHoras = 0;
            foreach (var a in asistencias)
            {
                if (!string.IsNullOrEmpty(a.HoraEntrada) && !string.IsNullOrEmpty(a.HoraSalida))
                {
                    if (TimeSpan.TryParse(a.HoraEntrada, out var ent) && TimeSpan.TryParse(a.HoraSalida, out var sal))
                    {
                        var diff = sal - ent;
                        if (diff.TotalSeconds < 0) diff = diff.Add(TimeSpan.FromDays(1));
                        totalHoras += diff.TotalHours;
                    }
                }
            }

            double subtotal = Math.Round(totalHoras * empleado.Pago, 2);
            double bono = (double)nudBono.Value;
            double total = subtotal + bono;

            string resultado = $@"
Empleado: {empleado.NombreCompleto}
Rango: {desde:yyyy-MM-dd} a {hasta:yyyy-MM-dd}
Horas trabajadas: {totalHoras:F2} h
Pago por hora: ${empleado.Pago:F2}
Subtotal: ${subtotal:F2}

Bono: ${bono:F2}
Motivo: {(string.IsNullOrEmpty(txtMotivoBono.Text) ? "Ninguno" : txtMotivoBono.Text)}

TOTAL A PAGAR: ${total:F2}
".Trim();

            lblResultado.Text = resultado;
            lblResultado.Tag = new { empleado, desde, hasta, totalHoras, subtotal, bono, total, motivo = txtMotivoBono.Text };
        }

        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            if (lblResultado.Tag == null)
            {
                MessageBox.Show("Primero calcule el pago.");
                return;
            }

            var datos = (dynamic)lblResultado.Tag;

            using var save = new SaveFileDialog();
            save.Filter = "PDF|*.pdf";
            save.FileName = $"Recibo_{datos.empleado.NombreCompleto}_{DateTime.Now:yyyyMMdd}.pdf";

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var doc = new Document(PageSize.A4, 40, 40, 40, 40);
                using var fs = new FileStream(save.FileName, FileMode.Create);
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                // Título
                var title = new Paragraph("RECIBO DE PAGO\n\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18));
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);

                // Contenido
                var content = new Paragraph();
                content.Font.Size = 11;
                content.Add($"Empleado: {datos.empleado.NombreCompleto}\n");
                content.Add($"Rango: {datos.desde:yyyy-MM-dd} a {datos.hasta:yyyy-MM-dd}\n");
                content.Add($"Horas trabajadas: {datos.totalHoras:F2} h\n");
                content.Add($"Pago por hora: ${datos.empleado.Pago:F2}\n");
                content.Add($"Subtotal: ${datos.subtotal:F2}\n\n");

                if (datos.bono > 0)
                {
                    content.Add($"Bono: ${datos.bono:F2}\n");
                    content.Add($"Motivo: {datos.motivo ?? "Ninguno"}\n\n");
                }

                content.Add($"TOTAL A PAGAR: ${datos.total:F2}\n");
                content.Add($"\nFecha de emisión: {DateTime.Now:yyyy-MM-dd}");

                doc.Add(content);
                doc.Close();

                MessageBox.Show("Recibo exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NominaForm_Load(object sender, EventArgs e)
        {
            var screen = Screen.FromControl(this).WorkingArea;
            if (this.Width > screen.Width || this.Height > screen.Height)
            {
                this.Width = Math.Min(this.Width, screen.Width - 20);
                this.Height = Math.Min(this.Height, screen.Height - 20);
            }
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
