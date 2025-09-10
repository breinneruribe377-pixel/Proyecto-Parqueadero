namespace proyecto_parqueadero
{
    partial class Fmr_espacio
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
            this.lb_codigo = new System.Windows.Forms.Label();
            this.lb_tipo = new System.Windows.Forms.Label();
            this.lb_estado = new System.Windows.Forms.Label();
            this.cb_Tipo = new System.Windows.Forms.ComboBox();
            this.cb_estado = new System.Windows.Forms.ComboBox();
            this.btn_Limpiar_E = new System.Windows.Forms.Button();
            this.btn_Eliminar_E = new System.Windows.Forms.Button();
            this.btn_Actualizar_E = new System.Windows.Forms.Button();
            this.btn_Agregar_E = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.iNICIOToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inicioToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txt_id = new System.Windows.Forms.TextBox();
            this.lb_id = new System.Windows.Forms.Label();
            this.cb_codigo = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lb_codigo
            // 
            this.lb_codigo.AutoSize = true;
            this.lb_codigo.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_codigo.Location = new System.Drawing.Point(25, 65);
            this.lb_codigo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_codigo.Name = "lb_codigo";
            this.lb_codigo.Size = new System.Drawing.Size(40, 13);
            this.lb_codigo.TabIndex = 10;
            this.lb_codigo.Text = "Codigo";
            // 
            // lb_tipo
            // 
            this.lb_tipo.AutoSize = true;
            this.lb_tipo.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_tipo.Location = new System.Drawing.Point(228, 67);
            this.lb_tipo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_tipo.Name = "lb_tipo";
            this.lb_tipo.Size = new System.Drawing.Size(28, 13);
            this.lb_tipo.TabIndex = 11;
            this.lb_tipo.Text = "Tipo";
            // 
            // lb_estado
            // 
            this.lb_estado.AutoSize = true;
            this.lb_estado.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_estado.Location = new System.Drawing.Point(412, 63);
            this.lb_estado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_estado.Name = "lb_estado";
            this.lb_estado.Size = new System.Drawing.Size(40, 13);
            this.lb_estado.TabIndex = 12;
            this.lb_estado.Text = "Estado";
            // 
            // cb_Tipo
            // 
            this.cb_Tipo.FormattingEnabled = true;
            this.cb_Tipo.Location = new System.Drawing.Point(272, 62);
            this.cb_Tipo.Name = "cb_Tipo";
            this.cb_Tipo.Size = new System.Drawing.Size(121, 21);
            this.cb_Tipo.TabIndex = 15;
            this.cb_Tipo.SelectedIndexChanged += new System.EventHandler(this.cb_tipo_SelectedIndexChanged);
            // 
            // cb_estado
            // 
            this.cb_estado.FormattingEnabled = true;
            this.cb_estado.Location = new System.Drawing.Point(459, 60);
            this.cb_estado.Name = "cb_estado";
            this.cb_estado.Size = new System.Drawing.Size(121, 21);
            this.cb_estado.TabIndex = 16;
            // 
            // btn_Limpiar_E
            // 
            this.btn_Limpiar_E.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Limpiar_E.Location = new System.Drawing.Point(480, 100);
            this.btn_Limpiar_E.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Limpiar_E.Name = "btn_Limpiar_E";
            this.btn_Limpiar_E.Size = new System.Drawing.Size(100, 39);
            this.btn_Limpiar_E.TabIndex = 20;
            this.btn_Limpiar_E.Text = "Limpiar";
            this.btn_Limpiar_E.UseVisualStyleBackColor = false;
            this.btn_Limpiar_E.Click += new System.EventHandler(this.btn_Limpiar_E_Click);
            // 
            // btn_Eliminar_E
            // 
            this.btn_Eliminar_E.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Eliminar_E.Location = new System.Drawing.Point(324, 100);
            this.btn_Eliminar_E.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Eliminar_E.Name = "btn_Eliminar_E";
            this.btn_Eliminar_E.Size = new System.Drawing.Size(100, 39);
            this.btn_Eliminar_E.TabIndex = 19;
            this.btn_Eliminar_E.Text = "Eliminar";
            this.btn_Eliminar_E.UseVisualStyleBackColor = false;
            this.btn_Eliminar_E.Click += new System.EventHandler(this.btn_Eliminar_E_Click);
            // 
            // btn_Actualizar_E
            // 
            this.btn_Actualizar_E.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Actualizar_E.Location = new System.Drawing.Point(178, 100);
            this.btn_Actualizar_E.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Actualizar_E.Name = "btn_Actualizar_E";
            this.btn_Actualizar_E.Size = new System.Drawing.Size(100, 39);
            this.btn_Actualizar_E.TabIndex = 18;
            this.btn_Actualizar_E.Text = "Actualizar";
            this.btn_Actualizar_E.UseVisualStyleBackColor = false;
            this.btn_Actualizar_E.Click += new System.EventHandler(this.btn_Actualizar_E_Click);
            // 
            // btn_Agregar_E
            // 
            this.btn_Agregar_E.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Agregar_E.Location = new System.Drawing.Point(43, 100);
            this.btn_Agregar_E.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Agregar_E.Name = "btn_Agregar_E";
            this.btn_Agregar_E.Size = new System.Drawing.Size(100, 39);
            this.btn_Agregar_E.TabIndex = 17;
            this.btn_Agregar_E.Text = "Agregar";
            this.btn_Agregar_E.UseVisualStyleBackColor = false;
            this.btn_Agregar_E.Click += new System.EventHandler(this.btn_Agregar_E_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.PowderBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(13, 145);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(672, 150);
            this.dataGridView1.TabIndex = 21;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.iNICIOToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(703, 24);
            this.menuStrip1.TabIndex = 22;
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
            // txt_id
            // 
            this.txt_id.Location = new System.Drawing.Point(67, 27);
            this.txt_id.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_id.Name = "txt_id";
            this.txt_id.Size = new System.Drawing.Size(132, 20);
            this.txt_id.TabIndex = 24;
            // 
            // lb_id
            // 
            this.lb_id.AutoSize = true;
            this.lb_id.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_id.Location = new System.Drawing.Point(25, 29);
            this.lb_id.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_id.Name = "lb_id";
            this.lb_id.Size = new System.Drawing.Size(18, 13);
            this.lb_id.TabIndex = 23;
            this.lb_id.Text = "ID";
            // 
            // cb_codigo
            // 
            this.cb_codigo.FormattingEnabled = true;
            this.cb_codigo.Location = new System.Drawing.Point(72, 59);
            this.cb_codigo.Name = "cb_codigo";
            this.cb_codigo.Size = new System.Drawing.Size(121, 21);
            this.cb_codigo.TabIndex = 25;
            // 
            // Fmr_espacio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::proyecto_parqueadero.Properties.Resources.istockphoto_1400891277_612x612;
            this.ClientSize = new System.Drawing.Size(703, 308);
            this.Controls.Add(this.cb_codigo);
            this.Controls.Add(this.txt_id);
            this.Controls.Add(this.lb_id);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btn_Limpiar_E);
            this.Controls.Add(this.btn_Eliminar_E);
            this.Controls.Add(this.btn_Actualizar_E);
            this.Controls.Add(this.btn_Agregar_E);
            this.Controls.Add(this.cb_estado);
            this.Controls.Add(this.cb_Tipo);
            this.Controls.Add(this.lb_estado);
            this.Controls.Add(this.lb_tipo);
            this.Controls.Add(this.lb_codigo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Fmr_espacio";
            this.Text = "parking";
            this.Load += new System.EventHandler(this.Fmr_espacio_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_codigo;
        private System.Windows.Forms.Label lb_tipo;
        private System.Windows.Forms.Label lb_estado;
        private System.Windows.Forms.ComboBox cb_Tipo;
        private System.Windows.Forms.ComboBox cb_estado;
        private System.Windows.Forms.Button btn_Limpiar_E;
        private System.Windows.Forms.Button btn_Eliminar_E;
        private System.Windows.Forms.Button btn_Actualizar_E;
        private System.Windows.Forms.Button btn_Agregar_E;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem iNICIOToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inicioToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cerrarToolStripMenuItem;
        private System.Windows.Forms.TextBox txt_id;
        private System.Windows.Forms.Label lb_id;
        private System.Windows.Forms.ComboBox cb_codigo;
    }
}