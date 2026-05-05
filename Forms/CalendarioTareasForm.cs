using ClosedXML.Excel;
using GimnasioAtlasGestionEmpleados.Data.Repositorios;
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

namespace GimnasioAtlasGestionEmpleados.Forms
{
    public partial class CalendarioTareasForm : Form
    {
        private readonly TareaRepository _tareaRepo = new TareaRepository();
        private readonly EmpleadoRepository _empleadoRepo = new EmpleadoRepository();
        private DateTime _fechaSemanaActual = DateTime.Today;
        public CalendarioTareasForm()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        private void CalendarioTareasForm_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
            MostrarSemana(DateTime.Today);
            dgvTareas.CellDoubleClick += dgvTareas_CellDoubleClick;

            var screen = Screen.FromControl(this).WorkingArea;
            if (this.Width > screen.Width || this.Height > screen.Height)
            {
                this.Width = Math.Min(this.Width, screen.Width - 20);
                this.Height = Math.Min(this.Height, screen.Height - 20);
            }
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void dgvTareas_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex <= 0) return;

            var empleadoNombre = dgvTareas.Rows[e.RowIndex].Cells[0].Value?.ToString();
            var diaColumna = dgvTareas.Columns[e.ColumnIndex].HeaderText;

            string[] diasSemana = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado" };
            int diaIndex = Array.IndexOf(diasSemana, diaColumna);
            if (diaIndex == -1) return;

            DateTime lunes = _fechaSemanaActual.AddDays(-(int)_fechaSemanaActual.DayOfWeek + 1);
            DateTime fechaSeleccionada = lunes.AddDays(diaIndex);

            var empleados = _empleadoRepo.GetAll();
            var empleado = empleados.FirstOrDefault(emp => emp.NombreCompleto == empleadoNombre);
            if (empleado == null) return;

            var tareasDelDia = _tareaRepo.GetByWeek(fechaSeleccionada, fechaSeleccionada)
                .Where(t => t.IdEmpleado == empleado.IdEmpleado &&
                           t.Fecha == fechaSeleccionada.ToString("yyyy-MM-dd"))
                .ToList();

            if (!tareasDelDia.Any())
            {
                MessageBox.Show("No hay tareas para este día.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string titulo = $"Tareas de {empleado.NombreCompleto} - {fechaSeleccionada:dddd, dd 'de' MMMM 'de' yyyy}";
            var detalleForm = new DetalleTareasDiaForm(titulo, tareasDelDia, () => MostrarSemana(_fechaSemanaActual));
            detalleForm.ShowDialog();
        }

        private void CargarEmpleados()
        {
            var empleados = _empleadoRepo.GetAll();
            cmbEmpleados.DataSource = empleados;
            cmbEmpleados.DisplayMember = "NombreCompleto";
            cmbEmpleados.ValueMember = "IdEmpleado";
        }

        private void MostrarSemana(DateTime fecha)
        {
            _fechaSemanaActual = fecha;
            DateTime lunes = fecha.AddDays(-(int)fecha.DayOfWeek + 1);
            DateTime sabado = lunes.AddDays(5);

            var tareasSemana = _tareaRepo.GetByWeek(lunes, sabado);
            var empleados = _empleadoRepo.GetAll();

            DataTable table = new DataTable();
            table.Columns.Add("Empleado");

            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado" };
            foreach (var dia in dias)
                table.Columns.Add(dia);

            foreach (var emp in empleados)
            {
                DataRow row = table.NewRow();
                row["Empleado"] = emp.NombreCompleto;

                for (int i = 0; i < dias.Length; i++)
                {
                    DateTime fechaDia = lunes.AddDays(i);
                    var tareasDelDia = tareasSemana
                        .Where(t => t.IdEmpleado == emp.IdEmpleado &&
                                   t.Fecha == fechaDia.ToString("yyyy-MM-dd"))
                        .OrderBy(t => t.HoraInicio)
                        .ToList();

                    if (tareasDelDia.Any())
                    {
                        string contenido = string.Join(Environment.NewLine,
                            tareasDelDia.Select(t => $"{t.HoraInicio} - {t.Descripcion}"));
                        row[dias[i]] = contenido;
                    }
                }

                table.Rows.Add(row);
            }

            dgvTareas.DataSource = table;
            dgvTareas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTareas.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvTareas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }


        private void btnAgregarTarea_Click(object sender, EventArgs e)
        {
            if (cmbEmpleados.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un empleado.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tarea = new Tarea
            {
                IdEmpleado = (int)cmbEmpleados.SelectedValue,
                Descripcion = txtTarea.Text.Trim(),
                Fecha = dtpFecha.Value.ToString("yyyy-MM-dd"),
                HoraInicio = dtpHoraInicio.Value.ToString("HH:mm"),
                HoraFin = dtpHoraFin.Value.ToString("HH:mm"),
                Estado = "Pendiente"
            };

            if (string.IsNullOrEmpty(tarea.Descripcion))
            {
                MessageBox.Show("La descripción no puede estar vacía.");
                return;
            }

            _tareaRepo.Insert(tarea);
            MostrarSemana(_fechaSemanaActual);
            txtTarea.Clear();
            MessageBox.Show("Tarea agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMarcarCompleta_Click(object sender, EventArgs e)
        {
          
        }

        private void btnEliminarTarea_Click(object sender, EventArgs e)
        {
            
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (dgvTareas.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook|*.xlsx";
                sfd.FileName = $"CalendarioTareas_{DateTime.Now:yyyyMMdd}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var wb = new ClosedXML.Excel.XLWorkbook())
                        {
                            var ws = wb.Worksheets.Add("Calendario");

                            // Encabezados
                            for (int i = 0; i < dgvTareas.Columns.Count; i++)
                            {
                                ws.Cell(1, i + 1).Value = dgvTareas.Columns[i].HeaderText;
                                ws.Cell(1, i + 1).Style.Font.Bold = true;
                                ws.Cell(1, i + 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;
                            }

                            // Datos
                            for (int i = 0; i < dgvTareas.Rows.Count; i++)
                            {
                                for (int j = 0; j < dgvTareas.Columns.Count; j++)
                                {
                                    ws.Cell(i + 2, j + 1).Value = dgvTareas.Rows[i].Cells[j].Value?.ToString();
                                }
                            }

                            ws.Columns().AdjustToContents();
                            wb.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("Calendario exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al exportar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
