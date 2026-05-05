using Gimnasio.GestionEmpleados.Data.Repositorios;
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

namespace GimnasioAtlasGestionEmpleados
{
    public partial class EmpleadoForm : Form
    {

        private readonly EmpleadoRepository _repo = new EmpleadoRepository();
        

        // ===== 1) Load: inicialización UI + carga datos =====
        public EmpleadoForm()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void EmpleadoForm_Load(object sender, EventArgs e)
        {
            if (cmbSexo.Items.Count == 0)
                cmbSexo.Items.AddRange(new object[] { "Masculino", "Femenino", "Otros" });

            cmbSexo.DropDownStyle = ComboBoxStyle.DropDownList;

            btnAgregar.Click -= btnAgregar_Click; btnAgregar.Click += btnAgregar_Click;
            btnEditar.Click -= btnEditar_Click; btnEditar.Click += btnEditar_Click;
            btnEliminar.Click -= btnEliminar_Click; btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click -= btnLimpiar_Click; btnLimpiar.Click += btnLimpiar_Click;
            txtBuscar.KeyUp -= txtBuscar_KeyUp; txtBuscar.KeyUp += txtBuscar_KeyUp;
            dgvEmpleados.SelectionChanged -= dgvEmpleados_SelectionChanged; dgvEmpleados.SelectionChanged += dgvEmpleados_SelectionChanged;

            CargarEmpleados();
            LimpiarCampos();

            var screen = Screen.FromControl(this).WorkingArea;
            if (this.Width > screen.Width || this.Height > screen.Height)
            {
                this.Width = Math.Min(this.Width, screen.Width - 20);
                this.Height = Math.Min(this.Height, screen.Height - 20);
            }
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // ===== 2) Cargar grilla (con filtro opcional) =====
        private void CargarEmpleados(string filtro = "")
        {
            var lista = _repo.GetAll();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                var s = filtro.Trim();
                lista = lista.Where(e =>
                    (e.PrimerNombre ?? "").IndexOf(s, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (e.PrimerApellido ?? "").IndexOf(s, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (e.SegundoApellido ?? "").IndexOf(s, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();
            }

            dgvEmpleados.AutoGenerateColumns = false;
            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = lista;

            if (dgvEmpleados.Columns.Count == 0)
            {
                dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdEmpleado", HeaderText = "ID", Visible = false });
                dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PrimerNombre", HeaderText = "Primer nombre" });
                dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SegundoNombre", HeaderText = "Segundo nombre" });
                dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PrimerApellido", HeaderText = "Primer apellido" });
                dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SegundoApellido", HeaderText = "Segundo apellido" });
                dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FechaIngreso", HeaderText = "Fecha ingreso" });
                dgvEmpleados.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Pago", HeaderText = "Pago por hora (C$)" });
            }

            dgvEmpleados.ClearSelection();
        }

        private void dgvEmpleados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private Empleado ConstruirEmpleadoDesdeCampos()
        {
            return new Empleado
            {
                PrimerNombre = txtPrimerNombre.Text.Trim(),
                SegundoNombre = txtSegundoNombre.Text.Trim(),
                PrimerApellido = txtPrimerApellido.Text.Trim(),
                SegundoApellido = txtSegundoApellido.Text.Trim(),
                FechaIngreso = dtpFechaIngreso.Value.ToString("yyyy-MM-dd"),
                Pago = (double)nudPago.Value,
                Sexo = cmbSexo.SelectedItem?.ToString() ?? ""
            };
        }

        private void LimpiarCampos()
        {
            txtPrimerNombre.Clear();
            txtSegundoNombre.Clear();
            txtPrimerApellido.Clear();
            txtSegundoApellido.Clear();
            dtpFechaIngreso.Value = DateTime.Today;
            nudPago.Value = 0;
            cmbSexo.SelectedIndex = -1;
            dgvEmpleados.ClearSelection();

        }

        private int IdEmpleadoSeleccionado()
        {
            if (dgvEmpleados.CurrentRow?.DataBoundItem is Empleado emp) return emp.IdEmpleado;
            return 0;
        }

        // ===== 4) Validaciones (según criterio profesional) =====
        // - Primer nombre y primer apellido: obligatorios
        // - Turno HH:mm válido y TurnoInicio < TurnoFin
        // - Edad 14..100
        // - Pago >= 0 (hasta 100000)
        // - Fecha ingreso no puede ser futura
        // - Fecha cumple no puede ser futura (opcional: coherencia simple con Edad)
        private bool ValidarFormulario(out string errores)
        {
            var msgs = new List<string>();

            if (string.IsNullOrWhiteSpace(txtPrimerNombre.Text))
                msgs.Add("• El primer nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(txtPrimerApellido.Text))
                msgs.Add("• El primer apellido es obligatorio.");
            if (nudPago.Value <= 0)
                msgs.Add("• El pago por hora debe ser mayor que 0.");
            if (dtpFechaIngreso.Value.Date > DateTime.Today)
                msgs.Add("• La fecha de ingreso no puede ser futura.");

            errores = string.Join("\n", msgs);
            return msgs.Count == 0;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

            try
            {
                if (!ValidarFormulario(out var err))
                {
                    MessageBox.Show(err, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var emp = ConstruirEmpleadoDesdeCampos();
                _repo.Insert(emp);

                MessageBox.Show("Empleado agregado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarEmpleados(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {

            try
            {
                var id = IdEmpleadoSeleccionado();
                if (id == 0) { MessageBox.Show("Selecciona un empleado.", "Atención"); return; }
                if (!ValidarFormulario(out var err))
                {
                    MessageBox.Show(err, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var emp = ConstruirEmpleadoDesdeCampos();
                emp.IdEmpleado = id;
                _repo.Update(emp);
                MessageBox.Show("Empleado actualizado.", "Éxito");
                CargarEmpleados(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar:\n" + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            try
            {
                var id = IdEmpleadoSeleccionado();
                if (id == 0) { MessageBox.Show("Selecciona un empleado."); return; }
                if (MessageBox.Show("¿Eliminar empleado?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

                _repo.Delete(id);
                MessageBox.Show("Empleado eliminado.");
                LimpiarCampos();
                CargarEmpleados(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar:\n" + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnRegistrarHuella_Click(object sender, EventArgs e)
        {
            
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            //CargarEmpleados(txtBuscar.Text);
        }

        private void txtBuscar_KeyUp(object sender, KeyEventArgs e)
        {
            CargarEmpleados(txtBuscar.Text);
        }

        private void dgvEmpleados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow?.DataBoundItem is Empleado emp)
            {
                txtPrimerNombre.Text = emp.PrimerNombre;
                txtSegundoNombre.Text = emp.SegundoNombre;
                txtPrimerApellido.Text = emp.PrimerApellido;
                txtSegundoApellido.Text = emp.SegundoApellido;

                if (DateTime.TryParse(emp.FechaIngreso, out var fi)) dtpFechaIngreso.Value = fi;
                nudPago.Value = (decimal)(emp.Pago < 0 ? 0 : emp.Pago);

                if (!string.IsNullOrEmpty(emp.Sexo) && cmbSexo.Items.Contains(emp.Sexo))
                    cmbSexo.SelectedItem = emp.Sexo;
                else
                    cmbSexo.SelectedIndex = -1;
            }
        }
    }
}
