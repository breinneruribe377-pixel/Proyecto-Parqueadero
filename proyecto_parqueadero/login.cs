using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto_parqueadero
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
            txtcon.PasswordChar = '*';
            txtcon_reg.PasswordChar = '*';
            chk2.Visible = true;
            chk1.Visible = false;
        }

        private bool ControlTimer = false;

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            if (!ControlTimer)
            {
                pLogin.Left += 10;
                panel1.BringToFront();
                if (pLogin.Left >= 400)
                {
                    timer1.Stop();
                    ControlTimer = true;
                }
            }
            else
            {
                pLogin.Left -= 10;
                panel2.BringToFront();
                if (pLogin.Left <= 0)
                {
                    timer1.Stop();
                    ControlTimer = false;
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btn_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chk1_CheckedChanged(object sender, EventArgs e)
        {
            if (chk1.Checked)
            {
                txtcon.PasswordChar = '*';
                chk1.Visible = false;
                chk2.Visible = true;
                chk2.Checked = false;
            }
        }

        private void chk2_CheckedChanged(object sender, EventArgs e)
        {
            if (chk2.Checked)
            {
                txtcon.PasswordChar = '\0';
                chk2.Visible = false;
                chk1.Visible = true;
                chk1.Checked = true;
            }
        }



     
        private void btn1_Click(object sender, EventArgs e)
        {
            string usuario = txtusu_reg.Text.Trim();
            string contraseña = txtcon_reg.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contraseña))
            {
                MessageBox.Show("Debe ingresar usuario y contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexionSQL"].ConnectionString))
            {
                string verificar = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @Usuario";
                SqlCommand cmdVerificar = new SqlCommand(verificar, cn);
                cmdVerificar.Parameters.AddWithValue("@Usuario", usuario);

                cn.Open();
                int existe = (int)cmdVerificar.ExecuteScalar();

                if (existe > 0)
                {
                    MessageBox.Show("Ese nombre de usuario ya está registrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cn.Close();
                    return;
                }

                string insertar = "INSERT INTO Usuarios (Usuario, Contraseña) VALUES (@Usuario, @Contraseña)";
                SqlCommand cmdInsertar = new SqlCommand(insertar, cn);
                cmdInsertar.Parameters.AddWithValue("@Usuario", usuario);
                cmdInsertar.Parameters.AddWithValue("@Contraseña", contraseña);
                cmdInsertar.ExecuteNonQuery();
                cn.Close();

                MessageBox.Show("Registro exitoso. Ahora puede iniciar sesión.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                timer1.Start();
            }
        }



        private void pictureBox3_Click_1(object sender, EventArgs e)
        {
            fmr_parquedero parquedero = new fmr_parquedero();
            parquedero.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string usuario = txtusu.Text.Trim();
            string contraseña = txtcon.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contraseña))
            {
                MessageBox.Show("Debe ingresar usuario y contraseña.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexionSQL"].ConnectionString))
            {
                try
                {
                    string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @Usuario AND Contraseña = @Contraseña";
                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@Contraseña", contraseña);

                    cn.Open();
                    int count = (int)cmd.ExecuteScalar();

                    if (count == 1)
                    {
                        SesionUsuario.UsuarioActual = usuario;
                        this.Close(); // ← ¡Clave! Para que Program.cs continúe con fmr_parquedero
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al intentar conectar con la base de datos:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
    }
}
