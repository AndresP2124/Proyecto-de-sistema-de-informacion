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
    public partial class DetalleTareasDiaForm : Form
    {
        private readonly TareaRepository _tareaRepo = new TareaRepository();
        private readonly List<Tarea> _tareas;
        private readonly Action _onTareaModified; // Para notificar cambios
        public DetalleTareasDiaForm(string titulo, List<Tarea> tareas, Action onTareaModified)
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            Text = titulo;
            lblTitulo.Text = titulo;
            _tareas = tareas;
            _onTareaModified = onTareaModified;
            CargarTareas();
        }

        private void CargarTareas()
        {
            dgvTareas.AutoGenerateColumns = false;
            dgvTareas.DataSource = null;

            if (dgvTareas.Columns.Count == 0)
            {
                dgvTareas.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "IdTarea",
                    HeaderText = "ID",
                    Visible = false
                });
                dgvTareas.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "HoraInicio",
                    HeaderText = "Hora Inicio"
                });
                dgvTareas.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "HoraFin",
                    HeaderText = "Hora Fin"
                });
                dgvTareas.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Descripcion",
                    HeaderText = "Descripción",
                    Width = 200
                });
                dgvTareas.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Estado",
                    HeaderText = "Estado"
                });
            }

            dgvTareas.DataSource = _tareas;
            dgvTareas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvTareas.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void btnMarcarCompleta_Click(object sender, EventArgs e)
        {
            if (dgvTareas.CurrentRow?.DataBoundItem is Tarea tarea)
            {
                _tareaRepo.UpdateEstado(tarea.IdTarea, "Completada");
                tarea.Estado = "Completada";
                dgvTareas.Refresh();
                _onTareaModified?.Invoke();
                MessageBox.Show("Tarea marcada como completada.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.CurrentRow?.DataBoundItem is Tarea tarea)
            {
                var confirm = MessageBox.Show(
                    "¿Está seguro de eliminar esta tarea?\n\n" + tarea.Descripcion,
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    _tareaRepo.Delete(tarea.IdTarea);
                    _tareas.Remove(tarea);
                    dgvTareas.DataSource = null;
                    dgvTareas.DataSource = _tareas;
                    _onTareaModified?.Invoke();
                    MessageBox.Show("Tarea eliminada.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void DetalleTareasDiaForm_Load(object sender, EventArgs e)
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
