namespace proyecto_parqueadero
{
    partial class Frm_vihiculos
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Limpiar = new System.Windows.Forms.Button();
            this.txt_id = new System.Windows.Forms.TextBox();
            this.lb_id = new System.Windows.Forms.Label();
            this.btn_Eliminar_V = new System.Windows.Forms.Button();
            this.btn_Actualizar_V = new System.Windows.Forms.Button();
            this.btn_Agregar_V = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txt_color = new System.Windows.Forms.TextBox();
            this.txt_modelo = new System.Windows.Forms.TextBox();
            this.txt_marca = new System.Windows.Forms.TextBox();
            this.txt_placa = new System.Windows.Forms.TextBox();
            this.cb_cliente = new System.Windows.Forms.ComboBox();
            this.lb_color = new System.Windows.Forms.Label();
            this.lb_modelo = new System.Windows.Forms.Label();
            this.lb_marca = new System.Windows.Forms.Label();
            this.lb_placa = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inicioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::proyecto_parqueadero.Properties.Resources.istockphoto_1400891277_612x612;
            this.panel1.Controls.Add(this.btn_Limpiar);
            this.panel1.Controls.Add(this.txt_id);
            this.panel1.Controls.Add(this.lb_id);
            this.panel1.Controls.Add(this.btn_Eliminar_V);
            this.panel1.Controls.Add(this.btn_Actualizar_V);
            this.panel1.Controls.Add(this.btn_Agregar_V);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.txt_color);
            this.panel1.Controls.Add(this.txt_modelo);
            this.panel1.Controls.Add(this.txt_marca);
            this.panel1.Controls.Add(this.txt_placa);
            this.panel1.Controls.Add(this.cb_cliente);
            this.panel1.Controls.Add(this.lb_color);
            this.panel1.Controls.Add(this.lb_modelo);
            this.panel1.Controls.Add(this.lb_marca);
            this.panel1.Controls.Add(this.lb_placa);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Location = new System.Drawing.Point(8, 7);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(620, 319);
            this.panel1.TabIndex = 0;
            // 
            // btn_Limpiar
            // 
            this.btn_Limpiar.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Limpiar.Location = new System.Drawing.Point(490, 173);
            this.btn_Limpiar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Limpiar.Name = "btn_Limpiar";
            this.btn_Limpiar.Size = new System.Drawing.Size(100, 35);
            this.btn_Limpiar.TabIndex = 17;
            this.btn_Limpiar.Text = "Limpiar";
            this.btn_Limpiar.UseVisualStyleBackColor = false;
            this.btn_Limpiar.Click += new System.EventHandler(this.btn_Limpiar_Click);
            // 
            // txt_id
            // 
            this.txt_id.Location = new System.Drawing.Point(370, 33);
            this.txt_id.Name = "txt_id";
            this.txt_id.Size = new System.Drawing.Size(118, 21);
            this.txt_id.TabIndex = 16;
            // 
            // lb_id
            // 
            this.lb_id.AutoSize = true;
            this.lb_id.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_id.Location = new System.Drawing.Point(309, 36);
            this.lb_id.Name = "lb_id";
            this.lb_id.Size = new System.Drawing.Size(21, 15);
            this.lb_id.TabIndex = 15;
            this.lb_id.Text = "ID";
            // 
            // btn_Eliminar_V
            // 
            this.btn_Eliminar_V.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Eliminar_V.Location = new System.Drawing.Point(341, 173);
            this.btn_Eliminar_V.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Eliminar_V.Name = "btn_Eliminar_V";
            this.btn_Eliminar_V.Size = new System.Drawing.Size(100, 35);
            this.btn_Eliminar_V.TabIndex = 14;
            this.btn_Eliminar_V.Text = "Eliminar";
            this.btn_Eliminar_V.UseVisualStyleBackColor = false;
            this.btn_Eliminar_V.Click += new System.EventHandler(this.btn_Eliminar_V_Click);
            // 
            // btn_Actualizar_V
            // 
            this.btn_Actualizar_V.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Actualizar_V.Location = new System.Drawing.Point(195, 173);
            this.btn_Actualizar_V.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Actualizar_V.Name = "btn_Actualizar_V";
            this.btn_Actualizar_V.Size = new System.Drawing.Size(100, 35);
            this.btn_Actualizar_V.TabIndex = 13;
            this.btn_Actualizar_V.Text = "Actualizar";
            this.btn_Actualizar_V.UseVisualStyleBackColor = false;
            this.btn_Actualizar_V.Click += new System.EventHandler(this.btn_Actualizar_V_Click);
            // 
            // btn_Agregar_V
            // 
            this.btn_Agregar_V.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Agregar_V.Location = new System.Drawing.Point(47, 173);
            this.btn_Agregar_V.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Agregar_V.Name = "btn_Agregar_V";
            this.btn_Agregar_V.Size = new System.Drawing.Size(100, 35);
            this.btn_Agregar_V.TabIndex = 12;
            this.btn_Agregar_V.Text = "Agregar";
            this.btn_Agregar_V.UseVisualStyleBackColor = false;
            this.btn_Agregar_V.Click += new System.EventHandler(this.btn_Agregar_V_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.PowderBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(4, 225);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(608, 88);
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // txt_color
            // 
            this.txt_color.Location = new System.Drawing.Point(370, 120);
            this.txt_color.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_color.Name = "txt_color";
            this.txt_color.Size = new System.Drawing.Size(118, 21);
            this.txt_color.TabIndex = 9;
            // 
            // txt_modelo
            // 
            this.txt_modelo.Location = new System.Drawing.Point(85, 120);
            this.txt_modelo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_modelo.Name = "txt_modelo";
            this.txt_modelo.Size = new System.Drawing.Size(132, 21);
            this.txt_modelo.TabIndex = 8;
            // 
            // txt_marca
            // 
            this.txt_marca.Location = new System.Drawing.Point(370, 81);
            this.txt_marca.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_marca.Name = "txt_marca";
            this.txt_marca.Size = new System.Drawing.Size(118, 21);
            this.txt_marca.TabIndex = 7;
            // 
            // txt_placa
            // 
            this.txt_placa.Location = new System.Drawing.Point(85, 78);
            this.txt_placa.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_placa.Name = "txt_placa";
            this.txt_placa.Size = new System.Drawing.Size(132, 21);
            this.txt_placa.TabIndex = 6;
            this.txt_placa.TextChanged += new System.EventHandler(this.txt_placa_TextChanged);
            // 
            // cb_cliente
            // 
            this.cb_cliente.FormattingEnabled = true;
            this.cb_cliente.Location = new System.Drawing.Point(96, 38);
            this.cb_cliente.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cb_cliente.Name = "cb_cliente";
            this.cb_cliente.Size = new System.Drawing.Size(121, 23);
            this.cb_cliente.TabIndex = 5;
            // 
            // lb_color
            // 
            this.lb_color.AutoSize = true;
            this.lb_color.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_color.Location = new System.Drawing.Point(309, 126);
            this.lb_color.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_color.Name = "lb_color";
            this.lb_color.Size = new System.Drawing.Size(41, 15);
            this.lb_color.TabIndex = 4;
            this.lb_color.Text = "Color";
            // 
            // lb_modelo
            // 
            this.lb_modelo.AutoSize = true;
            this.lb_modelo.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_modelo.Location = new System.Drawing.Point(19, 120);
            this.lb_modelo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_modelo.Name = "lb_modelo";
            this.lb_modelo.Size = new System.Drawing.Size(55, 15);
            this.lb_modelo.TabIndex = 3;
            this.lb_modelo.Text = "Modelo";
            // 
            // lb_marca
            // 
            this.lb_marca.AutoSize = true;
            this.lb_marca.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_marca.Location = new System.Drawing.Point(301, 84);
            this.lb_marca.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_marca.Name = "lb_marca";
            this.lb_marca.Size = new System.Drawing.Size(47, 15);
            this.lb_marca.TabIndex = 2;
            this.lb_marca.Text = "Marca";
            // 
            // lb_placa
            // 
            this.lb_placa.AutoSize = true;
            this.lb_placa.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_placa.Location = new System.Drawing.Point(31, 81);
            this.lb_placa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_placa.Name = "lb_placa";
            this.lb_placa.Size = new System.Drawing.Size(43, 15);
            this.lb_placa.TabIndex = 1;
            this.lb_placa.Text = "Placa";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.PowderBlue;
            this.label1.Location = new System.Drawing.Point(22, 38);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cliente";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(620, 24);
            this.menuStrip1.TabIndex = 18;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.inicioToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuToolStripMenuItem.Image = global::proyecto_parqueadero.Properties.Resources.menu;
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(28, 20);
            // 
            // inicioToolStripMenuItem
            // 
            this.inicioToolStripMenuItem.Image = global::proyecto_parqueadero.Properties.Resources.usertealhome_93359;
            this.inicioToolStripMenuItem.Name = "inicioToolStripMenuItem";
            this.inicioToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.inicioToolStripMenuItem.Text = "inicio";
            this.inicioToolStripMenuItem.Click += new System.EventHandler(this.inicioToolStripMenuItem_Click);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Image = global::proyecto_parqueadero.Properties.Resources.Delete_80_icon_icons_com_57340;
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.salirToolStripMenuItem.Text = "salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // Frm_vihiculos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.BackgroundImage = global::proyecto_parqueadero.Properties.Resources.istockphoto_1400891277_612x612;
            this.ClientSize = new System.Drawing.Size(659, 324);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Frm_vihiculos";
            this.Text = "vihiculos";
            this.Load += new System.EventHandler(this.Frm_vihuculos_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txt_color;
        private System.Windows.Forms.TextBox txt_modelo;
        private System.Windows.Forms.TextBox txt_marca;
        private System.Windows.Forms.TextBox txt_placa;
        private System.Windows.Forms.ComboBox cb_cliente;
        private System.Windows.Forms.Label lb_color;
        private System.Windows.Forms.Label lb_modelo;
        private System.Windows.Forms.Label lb_marca;
        private System.Windows.Forms.Label lb_placa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_Eliminar_V;
        private System.Windows.Forms.Button btn_Actualizar_V;
        private System.Windows.Forms.Button btn_Agregar_V;
        private System.Windows.Forms.Label lb_id;
        private System.Windows.Forms.TextBox txt_id;
        private System.Windows.Forms.Button btn_Limpiar;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inicioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
    }
}