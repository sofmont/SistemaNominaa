using SistemaNominaa.Interfaces;
using SistemaNominaa.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaNominaa
{
    public partial class FrmNomina : Form
    {
        private List<Empleado> listaEmpleados = new List<Empleado>();

        public FrmNomina()
        {
            InitializeComponent();

            cmbTipoEmpleado.Items.Add("Asalariado");
            cmbTipoEmpleado.Items.Add("Por Horas");
            cmbTipoEmpleado.SelectedIndex = 0;
        }

        private void cmbTipoEmpleado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipoEmpleado.SelectedItem.ToString() == "Asalariado")
            {
                lblDinamico.Text = "Sueldo Mensual:";
                lblPagoHora.Visible = false;
                txtPagoHora.Visible = false;
                txtPagoHora.Clear();
            }
            else if (cmbTipoEmpleado.SelectedItem.ToString() == "Por Horas")
            {
                lblDinamico.Text = "Horas Trabajadas:";

                lblPagoHora.Visible = true;
                txtPagoHora.Visible = true;
                lblPagoHora.Text = "Pago por Hora:";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) || string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtSueldoOhoras.Text))
            {
                MessageBox.Show("Por favor, llene el ID, Nombre y el campo de Sueldo/Horas.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string id = txtId.Text;
                string nombre = txtNombre.Text;

                if (cmbTipoEmpleado.SelectedItem.ToString() == "Asalariado")
                {
                    decimal salario = Convert.ToDecimal(txtSueldoOhoras.Text);

                    listaEmpleados.Add(new EmpleadoAsalariado(id, nombre, salario));
                }
                else if (cmbTipoEmpleado.SelectedItem.ToString() == "Por Horas")
                {
                    if (string.IsNullOrEmpty(txtPagoHora.Text))
                    {
                        MessageBox.Show("Para un empleado por horas debe especificar el Pago por Hora.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int horas = Convert.ToInt32(txtSueldoOhoras.Text);
                    decimal pagoHora = Convert.ToDecimal(txtPagoHora.Text);

                    listaEmpleados.Add(new EmpleadoPorHoras(id, nombre, horas, pagoHora));
                }

                ActualizarTablaNomina();
                LimpiarControles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en el formato de los datos numéricos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarTablaNomina()
        {
            dgvEmpleados.Rows.Clear();

            foreach (Empleado emp in listaEmpleados)
            {
                decimal salarioBase = emp.CalcularSalario();
                decimal bono = 0;

                if (emp is IBonificable empleadoConBono)
                {
                    bono = empleadoConBono.CalcularBono();
                }

                decimal totalPagar = salarioBase + bono;

                dgvEmpleados.Rows.Add(emp.IdEmpleado, emp.Nombre, $"${salarioBase:N2}", $"${bono:N2}", $"${totalPagar:N2}");
            }
        }
        private void LimpiarControles()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtSueldoOhoras.Clear();
            txtPagoHora.Clear();
            txtId.Focus(); 
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarControles();
        }
    }
}
