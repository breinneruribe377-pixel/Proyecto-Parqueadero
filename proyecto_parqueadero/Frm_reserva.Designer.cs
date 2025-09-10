namespace proyecto_parqueadero
{
    partial class Frm_reserva
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.iNICIOToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inicioToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cb_espacio = new System.Windows.Forms.ComboBox();
            this.cb_vehiculo = new System.Windows.Forms.ComboBox();
            this.lb_estado = new System.Windows.Forms.Label();
            this.lb_entrada = new System.Windows.Forms.Label();
            this.dt_entrada = new System.Windows.Forms.DateTimePicker();
            this.dt_salida = new System.Windows.Forms.DateTimePicker();
            this.lb_Vehiculo = new System.Windows.Forms.Label();
            this.lb_Espacio = new System.Windows.Forms.Label();
            this.btn_Limpiar_r = new System.Windows.Forms.Button();
            this.btn_Eliminar_r = new System.Windows.Forms.Button();
            this.btn_Actualizar_r = new System.Windows.Forms.Button();
            this.btn_Agregar_r = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lb_id = new System.Windows.Forms.Label();
            this.txt_id = new System.Windows.Forms.TextBox();
            this.txt_costos = new System.Windows.Forms.TextBox();
            this.lb_costo = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.iNICIOToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(688, 24);
            this.menuStrip1.TabIndex = 23;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // iNICIOToolStripMenuItem
            // 
            this.iNICIOToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.inicioToolStripMenuItem1,
            this.cerrarToolStripMenuItem});
            this.iNICIOToolStripMenuItem.Image = global::proyecto_parqueadero.Properties.Resources.menu;
            this.iNICIOToolStripMenuItem.Name = "iNICIOToolStripMenuItem";
            this.iNICIOToolStripMenuItem.Size = new System.Drawing.Size(28, 20);
            // 
            // inicioToolStripMenuItem1
            // 
            this.inicioToolStripMenuItem1.Image = global::proyecto_parqueadero.Properties.Resources.usertealhome_93359;
            this.inicioToolStripMenuItem1.Name = "inicioToolStripMenuItem1";
            this.inicioToolStripMenuItem1.Size = new System.Drawing.Size(103, 22);
            this.inicioToolStripMenuItem1.Text = "Inicio";
            this.inicioToolStripMenuItem1.Click += new System.EventHandler(this.inicioToolStripMenuItem1_Click);
            // 
            // cerrarToolStripMenuItem
            // 
            this.cerrarToolStripMenuItem.Image = global::proyecto_parqueadero.Properties.Resources.Delete_80_icon_icons_com_57340;
            this.cerrarToolStripMenuItem.Name = "cerrarToolStripMenuItem";
            this.cerrarToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.cerrarToolStripMenuItem.Text = "Salir";
            this.cerrarToolStripMenuItem.Click += new System.EventHandler(this.cerrarToolStripMenuItem_Click);
            // 
            // cb_espacio
            // 
            this.cb_espacio.FormattingEnabled = true;
            this.cb_espacio.Location = new System.Drawing.Point(308, 47);
            this.cb_espacio.Name = "cb_espacio";
            this.cb_espacio.Size = new System.Drawing.Size(121, 21);
            this.cb_espacio.TabIndex = 26;
            // 
            // cb_vehiculo
            // 
            this.cb_vehiculo.FormattingEnabled = true;
            this.cb_vehiculo.Location = new System.Drawing.Point(93, 47);
            this.cb_vehiculo.Name = "cb_vehiculo";
            this.cb_vehiculo.Size = new System.Drawing.Size(121, 21);
            this.cb_vehiculo.TabIndex = 25;
            // 
            // lb_estado
            // 
            this.lb_estado.AutoSize = true;
            this.lb_estado.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_estado.Location = new System.Drawing.Point(328, 114);
            this.lb_estado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_estado.Name = "lb_estado";
            this.lb_estado.Size = new System.Drawing.Size(84, 13);
            this.lb_estado.TabIndex = 24;
            this.lb_estado.Text = "Fecha de Salida";
            // 
            // lb_entrada
            // 
            this.lb_entrada.AutoSize = true;
            this.lb_entrada.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_entrada.Location = new System.Drawing.Point(17, 114);
            this.lb_entrada.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_entrada.Name = "lb_entrada";
            this.lb_entrada.Size = new System.Drawing.Size(92, 13);
            this.lb_entrada.TabIndex = 27;
            this.lb_entrada.Text = "Fecha de Entrada";
            // 
            // dt_entrada
            // 
            this.dt_entrada.Location = new System.Drawing.Point(112, 107);
            this.dt_entrada.Name = "dt_entrada";
            this.dt_entrada.Size = new System.Drawing.Size(200, 20);
            this.dt_entrada.TabIndex = 28;
            // 
            // dt_salida
            // 
            this.dt_salida.Location = new System.Drawing.Point(419, 107);
            this.dt_salida.Name = "dt_salida";
            this.dt_salida.Size = new System.Drawing.Size(208, 20);
            this.dt_salida.TabIndex = 29;
            this.dt_salida.Value = new System.DateTime(2025, 6, 2, 2, 59, 42, 0);
            this.dt_salida.ValueChanged += new System.EventHandler(this.dtp_salida_ValueChanged);
            // 
            // lb_Vehiculo
            // 
            this.lb_Vehiculo.AutoSize = true;
            this.lb_Vehiculo.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_Vehiculo.Location = new System.Drawing.Point(33, 55);
            this.lb_Vehiculo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_Vehiculo.Name = "lb_Vehiculo";
            this.lb_Vehiculo.Size = new System.Drawing.Size(53, 13);
            this.lb_Vehiculo.TabIndex = 30;
            this.lb_Vehiculo.Text = " Vehículo";
            // 
            // lb_Espacio
            // 
            this.lb_Espacio.AutoSize = true;
            this.lb_Espacio.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_Espacio.Location = new System.Drawing.Point(256, 50);
            this.lb_Espacio.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_Espacio.Name = "lb_Espacio";
            this.lb_Espacio.Size = new System.Drawing.Size(45, 13);
            this.lb_Espacio.TabIndex = 31;
            this.lb_Espacio.Text = "Espacio";
            // 
            // btn_Limpiar_r
            // 
            this.btn_Limpiar_r.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Limpiar_r.Location = new System.Drawing.Point(477, 159);
            this.btn_Limpiar_r.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Limpiar_r.Name = "btn_Limpiar_r";
            this.btn_Limpiar_r.Size = new System.Drawing.Size(100, 36);
            this.btn_Limpiar_r.TabIndex = 35;
            this.btn_Limpiar_r.Text = "Limpiar";
            this.btn_Limpiar_r.UseVisualStyleBackColor = false;
            this.btn_Limpiar_r.Click += new System.EventHandler(this.btn_Limpiar_r_Click);
            // 
            // btn_Eliminar_r
            // 
            this.btn_Eliminar_r.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Eliminar_r.Location = new System.Drawing.Point(329, 159);
            this.btn_Eliminar_r.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Eliminar_r.Name = "btn_Eliminar_r";
            this.btn_Eliminar_r.Size = new System.Drawing.Size(100, 36);
            this.btn_Eliminar_r.TabIndex = 34;
            this.btn_Eliminar_r.Text = "Eliminar";
            this.btn_Eliminar_r.UseVisualStyleBackColor = false;
            this.btn_Eliminar_r.Click += new System.EventHandler(this.btn_Eliminar_r_Click);
            // 
            // btn_Actualizar_r
            // 
            this.btn_Actualizar_r.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Actualizar_r.Location = new System.Drawing.Point(178, 159);
            this.btn_Actualizar_r.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Actualizar_r.Name = "btn_Actualizar_r";
            this.btn_Actualizar_r.Size = new System.Drawing.Size(100, 36);
            this.btn_Actualizar_r.TabIndex = 33;
            this.btn_Actualizar_r.Text = "Actualizar";
            this.btn_Actualizar_r.UseVisualStyleBackColor = false;
            this.btn_Actualizar_r.Click += new System.EventHandler(this.btn_Actualizar_r_Click);
            // 
            // btn_Agregar_r
            // 
            this.btn_Agregar_r.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Agregar_r.Location = new System.Drawing.Point(20, 159);
            this.btn_Agregar_r.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Agregar_r.Name = "btn_Agregar_r";
            this.btn_Agregar_r.Size = new System.Drawing.Size(100, 36);
            this.btn_Agregar_r.TabIndex = 32;
            this.btn_Agregar_r.Text = "Reservar";
            this.btn_Agregar_r.UseVisualStyleBackColor = false;
            this.btn_Agregar_r.Click += new System.EventHandler(this.btn_Agregar_r_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.PowderBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 230);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(672, 150);
            this.dataGridView1.TabIndex = 36;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lb_id
            // 
            this.lb_id.AutoSize = true;
            this.lb_id.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_id.Location = new System.Drawing.Point(474, 50);
            this.lb_id.Name = "lb_id";
            this.lb_id.Size = new System.Drawing.Size(18, 13);
            this.lb_id.TabIndex = 37;
            this.lb_id.Text = "ID";
            // 
            // txt_id
            // 
            this.txt_id.Location = new System.Drawing.Point(509, 47);
            this.txt_id.Name = "txt_id";
            this.txt_id.Size = new System.Drawing.Size(100, 20);
            this.txt_id.TabIndex = 38;
            // 
            // txt_costos
            // 
            this.txt_costos.Location = new System.Drawing.Point(509, 81);
            this.txt_costos.Name = "txt_costos";
            this.txt_costos.Size = new System.Drawing.Size(100, 20);
            this.txt_costos.TabIndex = 40;
            // 
            // lb_costo
            // 
            this.lb_costo.AutoSize = true;
            this.lb_costo.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_costo.Location = new System.Drawing.Point(465, 84);
            this.lb_costo.Name = "lb_costo";
            this.lb_costo.Size = new System.Drawing.Size(38, 13);
            this.lb_costo.TabIndex = 39;
            this.lb_costo.Text = "costos";
            // 
            // Frm_reserva
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::proyecto_parqueadero.Properties.Resources.istockphoto_1400891277_612x612;
            this.ClientSize = new System.Drawing.Size(688, 379);
            this.Controls.Add(this.txt_costos);
            this.Controls.Add(this.lb_costo);
            this.Controls.Add(this.txt_id);
            this.Controls.Add(this.lb_id);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btn_Limpiar_r);
            this.Controls.Add(this.btn_Eliminar_r);
            this.Controls.Add(this.btn_Actualizar_r);
            this.Controls.Add(this.btn_Agregar_r);
            this.Controls.Add(this.lb_Espacio);
            this.Controls.Add(this.lb_Vehiculo);
            this.Controls.Add(this.dt_salida);
            this.Controls.Add(this.dt_entrada);
            this.Controls.Add(this.lb_entrada);
            this.Controls.Add(this.cb_espacio);
            this.Controls.Add(this.cb_vehiculo);
            this.Controls.Add(this.lb_estado);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_reserva";
            this.Text = "Frm_reserva";
            this.Load += new System.EventHandler(this.Frm_reserva_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem iNICIOToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inicioToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cerrarToolStripMenuItem;
        private System.Windows.Forms.ComboBox cb_espacio;
        private System.Windows.Forms.ComboBox cb_vehiculo;
        private System.Windows.Forms.Label lb_estado;
        private System.Windows.Forms.Label lb_entrada;
        private System.Windows.Forms.DateTimePicker dt_entrada;
        private System.Windows.Forms.DateTimePicker dt_salida;
        private System.Windows.Forms.Label lb_Vehiculo;
        private System.Windows.Forms.Label lb_Espacio;
        private System.Windows.Forms.Button btn_Limpiar_r;
        private System.Windows.Forms.Button btn_Eliminar_r;
        private System.Windows.Forms.Button btn_Actualizar_r;
        private System.Windows.Forms.Button btn_Agregar_r;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lb_id;
        private System.Windows.Forms.TextBox txt_id;
        private System.Windows.Forms.TextBox txt_costos;
        private System.Windows.Forms.Label lb_costo;
    }
}