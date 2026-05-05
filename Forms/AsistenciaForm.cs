using Gimnasio.GestionEmpleados.Data.Repositorios;
using GimnasioAtlasGestionEmpleados.Data.Repositorios;
using GimnasioAtlasGestionEmpleados.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace GimnasioAtlasGestionEmpleados.Forms
{
    public partial class AsistenciaForm : Form
    {
        private EmpleadoRepository _empleadoRepo = new EmpleadoRepository();
        private AsistenciaRepository _asistenciaRepo = new AsistenciaRepository();


        private DateTime _selectedDate = DateTime.Today;
        private List<Asistencia> _asistencias = new List<Asistencia>();

        public AsistenciaForm()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            CargarEmpleados();
            CargarAsistencias();
        }

        private void AsistenciaForm_Load(object sender, EventArgs e)
        {
            calendarAsistencia.MaxSelectionCount = 7;
            calendarAsistencia.DateChanged += CalendarAsistencia_DateChanged;
            _selectedDate = calendarAsistencia.SelectionStart.Date;

            CargarEmpleados();
            CargarAsistencias();

            var screen = Screen.FromControl(this).WorkingArea;
            if (this.Width > screen.Width || this.Height > screen.Height)
            {
                this.Width = Math.Min(this.Width, screen.Width - 20);
                this.Height = Math.Min(this.Height, screen.Height - 20);
            }
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void CalendarAsistencia_DateChanged(object sender, DateRangeEventArgs e)
        {
            // cuando el usuario cambia selección, actualizamos fecha seleccionada y recargamos
            _selectedDate = calendarAsistencia.SelectionStart.Date;
            CargarAsistencias();
        }

        private void CargarEmpleados()
        {
            var empleados = _empleadoRepo.GetAll();
            cmbEmpleados.DataSource = empleados;
            cmbEmpleados.DisplayMember = "NombreCompleto";
            cmbEmpleados.ValueMember = "IdEmpleado";
            cmbEmpleados.SelectedIndex = -1;
        }

        private void CargarAsistencias()
        {
            var start = calendarAsistencia.SelectionStart.Date;
            var end = calendarAsistencia.SelectionEnd.Date;

            // Obtener TODOS los registros (sin agrupar)
            _asistencias = _asistenciaRepo.GetByDateRange(start, end);

            dgvAsistencias.DataSource = null;
            dgvAsistencias.AutoGenerateColumns = false;

            if (dgvAsistencias.Columns.Count == 0)
            {
                dgvAsistencias.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NombreEmpleado", HeaderText = "Empleado" });
                dgvAsistencias.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Fecha", HeaderText = "Fecha" });
                dgvAsistencias.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoraEntrada", HeaderText = "Entrada", Name = "colEntrada" });
                dgvAsistencias.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoraSalida", HeaderText = "Salida", Name = "colSalida" });
            }

            dgvAsistencias.DataSource = _asistencias;
            dgvAsistencias.CellFormatting += dgvAsistencias_CellFormatting;
        }

        private string CalcularHorasTotales(List<Asistencia> asistenciasDelDia)
        {
            double totalHoras = 0;
            foreach (var a in asistenciasDelDia)
            {
                if (!string.IsNullOrEmpty(a.HoraEntrada) && !string.IsNullOrEmpty(a.HoraSalida))
                {
                    if (TimeSpan.TryParse(a.HoraEntrada, out var ent) &&
                        TimeSpan.TryParse(a.HoraSalida, out var sal))
                    {
                        var diff = sal - ent;
                        if (diff.TotalSeconds < 0)
                            diff = diff.Add(TimeSpan.FromDays(1)); // cruce de medianoche
                        totalHoras += diff.TotalHours;
                    }
                }
            }
            return $"{totalHoras:F2} h";
        }

        private void btnFiltrarFechas_Click(object sender, EventArgs e)
        {
            CargarAsistencias();
        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            if (cmbEmpleados.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un empleado.");
                return;
            }

            int idEmp = (int)cmbEmpleados.SelectedValue;
            string fecha = DateTime.Today.ToString("yyyy-MM-dd");
            string hora = DateTime.Now.ToString("HH:mm");

            // Verificar si ya hay una entrada sin salida
            var entradaAbierta = _asistenciaRepo.GetUltimaEntradaSinSalida(idEmp, fecha);
            if (entradaAbierta != null)
            {
                MessageBox.Show($"Ya registró una entrada a las {entradaAbierta.HoraEntrada}.\n" +
                                "Registre la salida primero.", "Advertencia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Crear nueva entrada
            var asistencia = new Asistencia
            {
                IdEmpleado = idEmp,
                Fecha = fecha,
                HoraEntrada = hora
            };
            _asistenciaRepo.Insert(asistencia);

            CargarAsistencias();
            MessageBox.Show($"Entrada registrada a las {hora}", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        //boton de registrar salida
        private void btnRegisSalida_Click(object sender, EventArgs e)
        {
            if (cmbEmpleados.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un empleado.");
                return;
            }

            int idEmp = (int)cmbEmpleados.SelectedValue;
            string fecha = DateTime.Today.ToString("yyyy-MM-dd");

            var entradaAbierta = _asistenciaRepo.GetUltimaEntradaSinSalida(idEmp, fecha);
            if (entradaAbierta == null)
            {
                MessageBox.Show("No hay una entrada activa para registrar salida.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string hora = DateTime.Now.ToString("HH:mm");
            entradaAbierta.HoraSalida = hora;
            _asistenciaRepo.Update(entradaAbierta);

            CargarAsistencias();
            MessageBox.Show($"Salida registrada a las {hora}", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //boton de reguistrar huella
        private void btnRegistrarHuella_Click(object sender, EventArgs e)
        {

        }

        private void dgvAsistencias_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (!_asistencias.Any())
            {
                MessageBox.Show("No hay registros para exportar.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog();
            sfd.Filter = "CSV|*.csv";
            sfd.FileName = $"Asistencia_{DateTime.Now:yyyyMMdd}.csv";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine("Empleado,Fecha,Entrada,Salida,Horas Trabajadas");
            foreach (var a in _asistencias)
            {
                var line = string.Join(",",
                    CsvSafe(a.NombreEmpleado),
                    CsvSafe(a.Fecha),
                    CsvSafe(a.HoraEntrada),
                    CsvSafe(a.HoraSalida),
                    CsvSafe(a.HorasTrabajadasStr)
                );
                sb.AppendLine(line);
            }
            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Exportado a CSV correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string CsvSafe(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
            {
                return $"\"{s.Replace("\"", "\"\"")}\"";
            }
            return s;
        }

        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            if (dgvAsistencias.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            using var save = new SaveFileDialog();
            save.Filter = "Archivo PDF (*.pdf)|*.pdf";
            save.FileName = $"Asistencias_{DateTime.Now:yyyyMMdd}.pdf";

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var doc = new Document(PageSize.A4, 10, 10, 10, 10);
                    using var fs = new FileStream(save.FileName, FileMode.Create);
                    PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    var title = new Paragraph("Reporte de Asistencias\n\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16));
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);

                    var table = new PdfPTable(5) { WidthPercentage = 100 };
                    string[] headers = { "Empleado", "Fecha", "Entrada", "Salida", "Horas Trabajadas" };
                    foreach (var header in headers)
                    {
                        var cell = new PdfPCell(new Phrase(header)) { BackgroundColor = new BaseColor(240, 240, 240) };
                        table.AddCell(cell);
                    }

                    foreach (DataGridViewRow row in dgvAsistencias.Rows)
                    {
                        if (row.IsNewRow) continue;
                        for (int i = 0; i < 5; i++)
                        {
                            var val = row.Cells[i].Value?.ToString() ?? "";
                            table.AddCell(val);
                        }
                    }

                    doc.Add(table);
                    doc.Close();
                    MessageBox.Show("PDF exportado con éxito.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvAsistencias_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var grid = (DataGridView)sender;
            var row = grid.Rows[e.RowIndex];
            var asistencia = row.DataBoundItem as Asistencia;
            if (asistencia == null) return;

            if (grid.Columns[e.ColumnIndex].Name == "colEntrada" && !string.IsNullOrEmpty(asistencia.HoraEntrada))
            {
                e.CellStyle.BackColor = Color.LightGreen;
                e.CellStyle.ForeColor = Color.DarkGreen;
            }
            else if (grid.Columns[e.ColumnIndex].Name == "colSalida" && !string.IsNullOrEmpty(asistencia.HoraSalida))
            {
                e.CellStyle.BackColor = Color.LightCoral;
                e.CellStyle.ForeColor = Color.DarkRed;
            }
        }



        private void btnMarkAbsences_Click(object sender, EventArgs e)
        {
           
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAplicarEstado_Click(object sender, EventArgs e)
        {
           

        }

        private Asistencia _asistencia_repo_GetSafe(int idEmp, DateTime fecha)
        {
            return _asistenciaRepo.GetByEmpleadoAndDate(idEmp, fecha.ToString("yyyy-MM-dd"));
        }

        private void chkCambioTurno_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void cmbEmpleadoTurnoOrigen_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void UpdateTurnoOrigenInfo()
        {
           
        }

       
    }
}
