using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using capa_Negocio_vehiculo;
using capa_entidad_vehiculo;
using capa_datos_Vehiculo;
using Capa_Negocio;
using Capa_Entidad;
using Capa_Datos;

namespace proyecto_parqueadero
{
    public partial class Frm_vihiculos : Form
    {
        CN_Vehiculos negocio = new CN_Vehiculos(); 
        CN_Clientes negocioClientes = new CN_Clientes();

        public Frm_vihiculos()
        {
            InitializeComponent();
        }

        private void Frm_vihuculos_Load(object sender, EventArgs e)
        {
            lb_id.Visible = false;
            txt_id.ReadOnly = true;
            txt_id.Visible = false;
            CargarClientes();
            ListarVehiculos();

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

        }

        private void CargarClientes()
        {
            cb_cliente.DataSource = negocioClientes.MostrarClientes();
            cb_cliente.DisplayMember = "Nombre";
            cb_cliente.ValueMember = "Id_Cliente";
        }

        private void ListarVehiculos()
        {
            dataGridView1.DataSource = negocio.MostrarVehiculos();
        }

        private void Limpiar()
        {
            txt_placa.Text = "";
            txt_marca.Text = "";
            txt_modelo.Text = "";
            txt_color.Text = "";
            cb_cliente.SelectedIndex = 0;
            txt_placa.Focus();
        }

    
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txt_placa.Text) ||
                string.IsNullOrWhiteSpace(txt_marca.Text) ||
                string.IsNullOrWhiteSpace(txt_modelo.Text) ||
                string.IsNullOrWhiteSpace(txt_color.Text))
            {
                MessageBox.Show("Todos los campos deben estar llenos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string patronPlaca = @"^[A-Z]{3,4}[0-9]{2,3}$";
            if (!Regex.IsMatch(txt_placa.Text.ToUpper(), patronPlaca))
            {
                MessageBox.Show("La placa es invalida.\nEjemplo: ABC123 o ABCD12", "Formato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_placa.Focus();
                return false;
            }

            return true;
        }

        private void btn_Agregar_V_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            Vehiculo nuevo = new Vehiculo()
            {
                Id_Cliente = Convert.ToInt32(cb_cliente.SelectedValue),
                Placa = txt_placa.Text.ToUpper(),
                Marca = txt_marca.Text,
                Modelo = txt_modelo.Text,
                Color = txt_color.Text
            };

            string mensaje;
            negocio.AgregarVehiculo(nuevo, out mensaje);
            MessageBox.Show(mensaje, "Resultado");
            ListarVehiculos();
            Limpiar();
        }

        private void btn_Actualizar_V_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_id.Text))
            {
                MessageBox.Show("Seleccione un vehículo para actualizar.");
                return;
            }

            if (!ValidarCampos()) return;

            Vehiculo v = new Vehiculo()
            {
                Id_Vehiculo = Convert.ToInt32(txt_id.Text),
                Id_Cliente = Convert.ToInt32(cb_cliente.SelectedValue),
                Placa = txt_placa.Text.ToUpper(),
                Marca = txt_marca.Text,
                Modelo = txt_modelo.Text,
                Color = txt_color.Text
            };

            string mensaje;
            negocio.ActualizarVehiculo(v, out mensaje);
            MessageBox.Show(mensaje, "Actualizado");
            ListarVehiculos();
            Limpiar();
        }

        private void btn_Eliminar_V_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_id.Text))
            {
                MessageBox.Show("Seleccione un vehículo para eliminar.");
                return;
            }

            Vehiculo v = new Vehiculo()
            {
                Id_Vehiculo = Convert.ToInt32(txt_id.Text)
            };

            string mensaje;
            negocio.EliminarVehiculo(v, out mensaje);
            MessageBox.Show(mensaje, "Eliminado");
            ListarVehiculos();
            Limpiar();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txt_id.Text = dataGridView1.Rows[e.RowIndex].Cells["Id_Vehiculo"].Value.ToString();
                cb_cliente.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["Id_Cliente"].Value;
                txt_placa.Text = dataGridView1.Rows[e.RowIndex].Cells["Placa"].Value.ToString();
                txt_marca.Text = dataGridView1.Rows[e.RowIndex].Cells["Marca"].Value.ToString();
                txt_modelo.Text = dataGridView1.Rows[e.RowIndex].Cells["Modelo"].Value.ToString();
                txt_color.Text = dataGridView1.Rows[e.RowIndex].Cells["Color"].Value.ToString();
            }
        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void inicioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmr_parquedero parquedero = new fmr_parquedero();
            parquedero.Show();
            this.Hide();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txt_placa_TextChanged(object sender, EventArgs e)
        {
        
            txt_placa.CharacterCasing = CharacterCasing.Upper;
        }
    }
}
