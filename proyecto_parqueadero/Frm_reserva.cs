using System;
using System.Data;
using System.Windows.Forms;
using capa_entidad_reserva;
using capa_negocio_reserva;
using capa_Negocio_vehiculo;
using capa_negocio_espacio;

namespace proyecto_parqueadero
{
    public partial class Frm_reserva : Form
    {
        CN_Reservas negocioReserva = new CN_Reservas();
        CN_Vehiculos negocioVehiculo = new CN_Vehiculos();
        CN_Espacios negocioEspacio = new CN_Espacios();
        CN_Tarifas negocioTarifa = new CN_Tarifas();
        private int espacioAnterior = -1;


        public Frm_reserva()
        {
            InitializeComponent();
        }

        private void Frm_reserva_Load(object sender, EventArgs e)
        {
            lb_id.Visible = false;
            txt_id.ReadOnly = true;
            txt_id.Visible = false;

            CargarCombos();
            ListarReservas();

            dt_entrada.Format = DateTimePickerFormat.Custom;
            dt_entrada.CustomFormat = "HH:mm";
            dt_entrada.ShowUpDown = true;

            dt_salida.Format = DateTimePickerFormat.Custom;
            dt_salida.CustomFormat = "HH:mm";
            dt_salida.ShowUpDown = true;

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void CargarCombos()
        {
            cb_vehiculo.DataSource = negocioVehiculo.MostrarVehiculos();
            cb_vehiculo.DisplayMember = "Placa";
            cb_vehiculo.ValueMember = "Id_Vehiculo";

            cb_espacio.DataSource = negocioEspacio.MostrarEspaciosDisponibles();
            cb_espacio.DisplayMember = "Codigo";
            cb_espacio.ValueMember = "Id_Espacio";
        }

        private void ListarReservas()
        {
            dataGridView1.DataSource = negocioReserva.MostrarReservas();
        }

        private void Limpiar()
        {
            txt_id.Clear();
            cb_vehiculo.SelectedIndex = -1;
            cb_espacio.SelectedIndex = -1;
            dt_entrada.Value = DateTime.Now;
            dt_salida.Value = DateTime.Now;
            txt_costos.Clear();
        }

        private void btn_Agregar_r_Click(object sender, EventArgs e)
        {
            if (cb_vehiculo.SelectedIndex == -1 || cb_espacio.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un vehículo y un espacio.");
                return;
            }

            int idVehiculo = Convert.ToInt32(cb_vehiculo.SelectedValue);
            int idEspacio = Convert.ToInt32(cb_espacio.SelectedValue);
            string estado = negocioEspacio.ObtenerEstadoEspacio(idEspacio);

            // Validación de espacio
            if (estado != "Disponible")
            {
                MessageBox.Show("Este espacio ya está ocupado. Seleccione otro.");
                return;
            }

            // Validación de vehículo ya reservado
            if (negocioReserva.VehiculoYaReservado(idVehiculo))
            {
                MessageBox.Show("Este vehículo ya tiene una reserva activa.");
                return;
            }

            string tipoVehiculo = negocioEspacio.ObtenerTipoEspacio(idEspacio);
            decimal tarifa = negocioTarifa.ObtenerTarifa(tipoVehiculo);

            TimeSpan duracion = dt_salida.Value - dt_entrada.Value;
            double horas = Math.Ceiling(duracion.TotalHours);
            if (horas >= 0)
            {
                MessageBox.Show("La hora de salida debe ser mayor a la de entrada.");
                return;
            }

            decimal costo = tarifa * (decimal)horas;

            Reserva nueva = new Reserva()
            {
                Id_Vehiculo = idVehiculo,
                Id_Espacio = idEspacio,
                Fecha_Entrada = dt_entrada.Value,
                Fecha_Salida = dt_salida.Value,
                Costo = costo
            };

            string mensaje;
            negocioReserva.AgregarReserva(nueva, out mensaje);

            negocioEspacio.CambiarEstadoEspacio(idEspacio, "Ocupado");

            MessageBox.Show(mensaje, "Resultado");
            ListarReservas();
            CargarCombos();
            Limpiar();
        }


        private void btn_Actualizar_r_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_id.Text))
            {
                MessageBox.Show("Seleccione una reserva para actualizar.");
                return;
            }

            int idNuevoEspacio = Convert.ToInt32(cb_espacio.SelectedValue);

            // Cambiar el estado del espacio anterior si cambió
            if (espacioAnterior != idNuevoEspacio)
            {
                negocioEspacio.CambiarEstadoEspacio(espacioAnterior, "Disponible");
                negocioEspacio.CambiarEstadoEspacio(idNuevoEspacio, "Ocupado");
            }

            Reserva r = new Reserva()
            {
                Id_Reserva = Convert.ToInt32(txt_id.Text),
                Id_Vehiculo = Convert.ToInt32(cb_vehiculo.SelectedValue),
                Id_Espacio = idNuevoEspacio,
                Fecha_Entrada = dt_entrada.Value,
                Fecha_Salida = dt_salida.Value
            };

            string mensaje;
            negocioReserva.ActualizarReserva(r, out mensaje);
            MessageBox.Show(mensaje, "Actualizado");

            ListarReservas();
            CargarCombos();
            Limpiar();
        }


        private void btn_Eliminar_r_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_id.Text))
            {
                MessageBox.Show("Seleccione una reserva para eliminar.");
                return;
            }

            int idEspacio = Convert.ToInt32(cb_espacio.SelectedValue);

            Reserva r = new Reserva()
            {
                Id_Reserva = Convert.ToInt32(txt_id.Text)
            };

            string mensaje;
            negocioReserva.EliminarReserva(r, out mensaje);

            negocioEspacio.CambiarEstadoEspacio(idEspacio, "Disponible");

            MessageBox.Show(mensaje, "Eliminado");
            ListarReservas();
            CargarCombos();
            Limpiar();
        }

        private void btn_Limpiar_r_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    txt_id.Text = dataGridView1.Rows[e.RowIndex].Cells["Id_Reserva"].Value.ToString();
                    cb_vehiculo.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["Id_Vehiculo"].Value;

                    espacioAnterior = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Id_Espacio"].Value); // ← CAPTURA
                    cb_espacio.SelectedValue = espacioAnterior;

                    dt_entrada.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["Fecha_Entrada"].Value);
                    dt_salida.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["Fecha_Salida"].Value);
                    txt_costos.Text = dataGridView1.Rows[e.RowIndex].Cells["Costo"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar la fila: " + ex.Message);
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

        private void dtp_salida_ValueChanged(object sender, EventArgs e)
        {
            // Aquí podrías recalcular el costo si lo deseas automáticamente
        }
    }
}
