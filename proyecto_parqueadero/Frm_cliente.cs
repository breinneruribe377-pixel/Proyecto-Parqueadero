using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_Entidad;
using Capa_Negocio;
using System.Text.RegularExpressions;

namespace proyecto_parqueadero
{
    public partial class Frm_cliente : Form
    {
        CN_Clientes negocio = new CN_Clientes();

        public Frm_cliente()
        {
            InitializeComponent();
            this.txt_tele.KeyPress += new KeyPressEventHandler(txt_tele_KeyPress);
        }

        private void Frm_cliente_Load(object sender, EventArgs e)
        {
            ListarClientes();
            txt_ID.Enabled = false;

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

        }

        private void ListarClientes()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = negocio.MostrarClientes();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txt_nom.Text) ||
                string.IsNullOrWhiteSpace(txt_ape.Text) ||
                string.IsNullOrWhiteSpace(txt_tele.Text) ||
                string.IsNullOrWhiteSpace(txt_correo.Text))
            {
                MessageBox.Show("Todos los campos deben estar llenos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!Regex.IsMatch(txt_tele.Text, @"^\d{10}$"))
            {
                MessageBox.Show("El numero de telefono es invalido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tele.Focus();
                return false;
            }

            if (!txt_correo.Text.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("El correo ingresado es invalido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_correo.Focus();
                return false;
            }

            return true;
        }

        private void btn_Agregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            Cliente nuevo = new Cliente()
            {
                Nombre = txt_nom.Text,
                Apellido = txt_ape.Text,
                Telefono = txt_tele.Text,
                Correo = txt_correo.Text,
            };

            string mensaje;
            negocio.AgregarCliente(nuevo, out mensaje);
            MessageBox.Show(mensaje, "Resultado");

            ListarClientes();
            btn_Limpiar.PerformClick();
        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            txt_ID.Text = "";
            txt_nom.Text = "";
            txt_ape.Text = "";
            txt_tele.Text = "";
            txt_correo.Text = "";
            txt_nom.Focus();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txt_ID.Text = dataGridView1.Rows[e.RowIndex].Cells["Id_Cliente"].Value.ToString();
                txt_nom.Text = dataGridView1.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txt_ape.Text = dataGridView1.Rows[e.RowIndex].Cells["Apellido"].Value.ToString();
                txt_tele.Text = dataGridView1.Rows[e.RowIndex].Cells["Telefono"].Value.ToString();
                txt_correo.Text = dataGridView1.Rows[e.RowIndex].Cells["Correo"].Value.ToString();
            }
        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_ID.Text))
            {
                MessageBox.Show("Seleccione un cliente para eliminar.");
                return;
            }

            Cliente c = new Cliente()
            {
                Id_Cliente = Convert.ToInt32(txt_ID.Text)
            };

            string mensaje;
            negocio.EliminarCliente(c, out mensaje);
            MessageBox.Show(mensaje, "Eliminado");

            ListarClientes();
            btn_Limpiar.PerformClick();
        }

        private void btn_Actualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_ID.Text))
            {
                MessageBox.Show("Seleccione un cliente para actualizar.");
                return;
            }

            if (!ValidarCampos()) return;

            Cliente c = new Cliente()
            {
                Id_Cliente = Convert.ToInt32(txt_ID.Text),
                Nombre = txt_nom.Text,
                Apellido = txt_ape.Text,
                Telefono = txt_tele.Text,
                Correo = txt_correo.Text
            };

            string mensaje;
            negocio.ActualizarCliente(c, out mensaje);
            MessageBox.Show(mensaje, "Actualización");

            ListarClientes();
            btn_Limpiar.PerformClick();
        }

        private void txt_tele_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permitir números y backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void inicioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fmr_parquedero parquedero = new fmr_parquedero();
            parquedero.Show();
            this.Hide();
        }

        private void cerrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}

