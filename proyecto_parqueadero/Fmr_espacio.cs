using System;
using System.Data;
using System.Windows.Forms;
using capa_entidad_espacio;
using capa_negocio_espacio;

namespace proyecto_parqueadero
{
    public partial class Fmr_espacio : Form
    {
        CN_Espacios negocio = new CN_Espacios();
        CN_Espacios negocioEspacio = new CN_Espacios();

        public Fmr_espacio()
        {
            InitializeComponent();
        }

        private void Fmr_espacio_Load(object sender, EventArgs e)
        {
            cb_estado.Items.AddRange(new string[] { "Disponible", "Ocupado", "Mantenimiento" });
            cb_Tipo.Items.AddRange(new string[] { "Carro", "Moto" });

            cb_codigo.Items.Clear();
            for (int i = 1; i <= 10; i++)
            {
                cb_codigo.Items.Add("E" + i.ToString("D3"));
            }

            CargarEspacios();
            Limpiar();

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

        }

        private void CargarEspacios()
        {
            dataGridView1.DataSource = negocio.MostrarEspacios();
        }

        private void ListarEspacios()
        {
            dataGridView1.DataSource = negocioEspacio.MostrarEspacios();
        }

        private void Limpiar()
        {
            txt_id.Clear();
            cb_codigo.SelectedIndex = -1;
            cb_Tipo.SelectedIndex = -1;
            cb_estado.SelectedIndex = -1;
            cb_codigo.Focus();
        }

        private bool ValidarEntrada()
        {
            if (string.IsNullOrWhiteSpace(cb_codigo.Text))
            {
                MessageBox.Show("Debe seleccionar un código.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cb_codigo.Focus();
                return false;
            }

            if (!cb_Tipo.Items.Contains(cb_Tipo.Text))
            {
                MessageBox.Show("Seleccione un tipo válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cb_Tipo.Focus();
                return false;
            }

            if (!cb_estado.Items.Contains(cb_estado.Text))
            {
                MessageBox.Show("Seleccione un estado válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cb_estado.Focus();
                return false;
            }

            return true;
        }

        private void btn_Agregar_E_Click(object sender, EventArgs e)
        {
            if (!ValidarEntrada()) return;
            if (EspacioOcupado(cb_codigo.Text))
            {
                MessageBox.Show("El espacio ya está ocupado y no puede registrarse.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (CodigoYaExiste(cb_codigo.Text))
            {
                MessageBox.Show("Ese código ya está registrado. No se puede duplicar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            espacio nuevo = new espacio()
            {
                Codigo = cb_codigo.Text,
                Tipo = cb_Tipo.Text,
                Estado = cb_estado.Text
            };

            string mensaje;
            negocio.AgregarEspacio(nuevo, out mensaje);
            MessageBox.Show(mensaje, "Resultado");
            CargarEspacios();
            Limpiar();
        }

        private void btn_Actualizar_E_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_id.Text))
            {
                MessageBox.Show("Seleccione un espacio para actualizar.");
                return;
            }

            if (!ValidarEntrada()) return;

            espacio esp = new espacio()
            {
                Id_Espacio = Convert.ToInt32(txt_id.Text),
                Codigo = cb_codigo.Text,
                Tipo = cb_Tipo.Text,
                Estado = cb_estado.Text
            };

            string mensaje;
            negocio.ActualizarEspacio(esp, out mensaje);
            MessageBox.Show(mensaje, "Actualizado");
            CargarEspacios();
            Limpiar();
        }

        private void btn_Eliminar_E_Click(object sender, EventArgs e)
        {
            if (txt_id.Text != "")
            {
                espacio obj = new espacio
                {
                    Id_Espacio = Convert.ToInt32(txt_id.Text),
                    Codigo = cb_codigo.Text,
                    Tipo = cb_Tipo.Text,
                    Estado = "Disponible" // ← SOLO CAMBIA A DISPONIBLE
                };

                string mensaje = "";
                negocioEspacio.ActualizarEspacio(obj, out mensaje);
                MessageBox.Show("Estado cambiado a Disponible.\n" + mensaje, "Espacio actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ListarEspacios();
                Limpiar();
            }
            else
            {
                MessageBox.Show("Selecciona un espacio primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Limpiar_E_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txt_id.Text = dataGridView1.Rows[e.RowIndex].Cells["Id_Espacio"].Value.ToString();
                cb_codigo.Text = dataGridView1.Rows[e.RowIndex].Cells["Codigo"].Value.ToString();
                cb_Tipo.Text = dataGridView1.Rows[e.RowIndex].Cells["Tipo"].Value.ToString();
                cb_estado.Text = dataGridView1.Rows[e.RowIndex].Cells["Estado"].Value.ToString();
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

        private bool EspacioOcupado(string codigo)
        {
            DataTable espacios = negocio.MostrarEspacios();
            foreach (DataRow row in espacios.Rows)
            {
                if (row["Codigo"].ToString() == codigo && row["Estado"].ToString() == "Ocupado")
                {
                    return true;
                }
            }
            return false;
        }
        private bool CodigoYaExiste(string codigo)
        {
            DataTable espacios = negocio.MostrarEspacios();
            foreach (DataRow row in espacios.Rows)
            {
                if (row["Codigo"].ToString().Trim() == codigo.Trim())
                {
                    return true;
                }
            }
            return false;
        }
        private void cb_tipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Puedes implementar lógica adicional si lo necesitas
        }
    }
}
