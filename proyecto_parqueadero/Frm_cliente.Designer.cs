namespace proyecto_parqueadero
{
    partial class Frm_cliente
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
            this.components = new System.ComponentModel.Container();
            this.lb_nom = new System.Windows.Forms.Label();
            this.lb_tele = new System.Windows.Forms.Label();
            this.lb_ape = new System.Windows.Forms.Label();
            this.lb_correo = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txt_ID = new System.Windows.Forms.TextBox();
            this.lb_ID = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_Limpiar = new System.Windows.Forms.Button();
            this.btn_Eliminar = new System.Windows.Forms.Button();
            this.btn_Actualizar = new System.Windows.Forms.Button();
            this.btn_Agregar = new System.Windows.Forms.Button();
            this.txt_correo = new System.Windows.Forms.TextBox();
            this.txt_ape = new System.Windows.Forms.TextBox();
            this.txt_tele = new System.Windows.Forms.TextBox();
            this.txt_nom = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.iNICIOToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inicioToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lb_nom
            // 
            this.lb_nom.AutoSize = true;
            this.lb_nom.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_nom.Location = new System.Drawing.Point(21, 38);
            this.lb_nom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_nom.Name = "lb_nom";
            this.lb_nom.Size = new System.Drawing.Size(58, 15);
            this.lb_nom.TabIndex = 0;
            this.lb_nom.Text = "Nombre";
            // 
            // lb_tele
            // 
            this.lb_tele.AutoSize = true;
            this.lb_tele.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_tele.Location = new System.Drawing.Point(21, 76);
            this.lb_tele.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_tele.Name = "lb_tele";
            this.lb_tele.Size = new System.Drawing.Size(63, 15);
            this.lb_tele.TabIndex = 1;
            this.lb_tele.Text = "Telefono";
            // 
            // lb_ape
            // 
            this.lb_ape.AutoSize = true;
            this.lb_ape.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_ape.Location = new System.Drawing.Point(272, 38);
            this.lb_ape.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_ape.Name = "lb_ape";
            this.lb_ape.Size = new System.Drawing.Size(59, 15);
            this.lb_ape.TabIndex = 2;
            this.lb_ape.Text = "Apellido";
            // 
            // lb_correo
            // 
            this.lb_correo.AutoSize = true;
            this.lb_correo.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_correo.Location = new System.Drawing.Point(280, 76);
            this.lb_correo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_correo.Name = "lb_correo";
            this.lb_correo.Size = new System.Drawing.Size(50, 15);
            this.lb_correo.TabIndex = 3;
            this.lb_correo.Text = "Correo";
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::proyecto_parqueadero.Properties.Resources.istockphoto_1400891277_612x612;
            this.panel1.Controls.Add(this.txt_ID);
            this.panel1.Controls.Add(this.lb_ID);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.btn_Limpiar);
            this.panel1.Controls.Add(this.btn_Eliminar);
            this.panel1.Controls.Add(this.btn_Actualizar);
            this.panel1.Controls.Add(this.btn_Agregar);
            this.panel1.Controls.Add(this.txt_correo);
            this.panel1.Controls.Add(this.txt_ape);
            this.panel1.Controls.Add(this.txt_tele);
            this.panel1.Controls.Add(this.txt_nom);
            this.panel1.Controls.Add(this.lb_nom);
            this.panel1.Controls.Add(this.lb_tele);
            this.panel1.Controls.Add(this.lb_ape);
            this.panel1.Controls.Add(this.lb_correo);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Location = new System.Drawing.Point(16, 14);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(558, 368);
            this.panel1.TabIndex = 4;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // txt_ID
            // 
            this.txt_ID.Location = new System.Drawing.Point(95, 118);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.Size = new System.Drawing.Size(132, 21);
            this.txt_ID.TabIndex = 16;
            // 
            // lb_ID
            // 
            this.lb_ID.AutoSize = true;
            this.lb_ID.BackColor = System.Drawing.Color.PowderBlue;
            this.lb_ID.Location = new System.Drawing.Point(22, 118);
            this.lb_ID.Name = "lb_ID";
            this.lb_ID.Size = new System.Drawing.Size(21, 15);
            this.lb_ID.TabIndex = 15;
            this.lb_ID.Text = "ID";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.PowderBlue;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 215);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(550, 150);
            this.dataGridView1.TabIndex = 14;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btn_Limpiar
            // 
            this.btn_Limpiar.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Limpiar.Location = new System.Drawing.Point(349, 157);
            this.btn_Limpiar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Limpiar.Name = "btn_Limpiar";
            this.btn_Limpiar.Size = new System.Drawing.Size(100, 37);
            this.btn_Limpiar.TabIndex = 11;
            this.btn_Limpiar.Text = "Limpiar";
            this.btn_Limpiar.UseVisualStyleBackColor = false;
            this.btn_Limpiar.Click += new System.EventHandler(this.btn_Limpiar_Click);
            // 
            // btn_Eliminar
            // 
            this.btn_Eliminar.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Eliminar.Location = new System.Drawing.Point(241, 157);
            this.btn_Eliminar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Eliminar.Name = "btn_Eliminar";
            this.btn_Eliminar.Size = new System.Drawing.Size(100, 37);
            this.btn_Eliminar.TabIndex = 10;
            this.btn_Eliminar.Text = "Eliminar";
            this.btn_Eliminar.UseVisualStyleBackColor = false;
            this.btn_Eliminar.Click += new System.EventHandler(this.btn_Eliminar_Click);
            // 
            // btn_Actualizar
            // 
            this.btn_Actualizar.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Actualizar.Location = new System.Drawing.Point(133, 157);
            this.btn_Actualizar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Actualizar.Name = "btn_Actualizar";
            this.btn_Actualizar.Size = new System.Drawing.Size(100, 37);
            this.btn_Actualizar.TabIndex = 9;
            this.btn_Actualizar.Text = "Actualizar";
            this.btn_Actualizar.UseVisualStyleBackColor = false;
            this.btn_Actualizar.Click += new System.EventHandler(this.btn_Actualizar_Click);
            // 
            // btn_Agregar
            // 
            this.btn_Agregar.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_Agregar.Location = new System.Drawing.Point(25, 157);
            this.btn_Agregar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_Agregar.Name = "btn_Agregar";
            this.btn_Agregar.Size = new System.Drawing.Size(100, 37);
            this.btn_Agregar.TabIndex = 8;
            this.btn_Agregar.Text = "Agregar";
            this.btn_Agregar.UseVisualStyleBackColor = false;
            this.btn_Agregar.Click += new System.EventHandler(this.btn_Agregar_Click);
            // 
            // txt_correo
            // 
            this.txt_correo.Location = new System.Drawing.Point(339, 73);
            this.txt_correo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_correo.Name = "txt_correo";
            this.txt_correo.Size = new System.Drawing.Size(132, 21);
            this.txt_correo.TabIndex = 7;
            // 
            // txt_ape
            // 
            this.txt_ape.Location = new System.Drawing.Point(339, 30);
            this.txt_ape.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_ape.Name = "txt_ape";
            this.txt_ape.Size = new System.Drawing.Size(132, 21);
            this.txt_ape.TabIndex = 6;
            // 
            // txt_tele
            // 
            this.txt_tele.Location = new System.Drawing.Point(95, 73);
            this.txt_tele.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_tele.Name = "txt_tele";
            this.txt_tele.Size = new System.Drawing.Size(132, 21);
            this.txt_tele.TabIndex = 5;
            // 
            // txt_nom
            // 
            this.txt_nom.Location = new System.Drawing.Point(95, 35);
            this.txt_nom.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txt_nom.Name = "txt_nom";
            this.txt_nom.Size = new System.Drawing.Size(132, 21);
            this.txt_nom.TabIndex = 4;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.iNICIOToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(558, 24);
            this.menuStrip1.TabIndex = 13;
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
            this.inicioToolStripMenuItem1.Size = new System.Drawing.Size(180, 22);
            this.inicioToolStripMenuItem1.Text = "Inicio";
            this.inicioToolStripMenuItem1.Click += new System.EventHandler(this.inicioToolStripMenuItem1_Click);
            // 
            // cerrarToolStripMenuItem
            // 
            this.cerrarToolStripMenuItem.Image = global::proyecto_parqueadero.Properties.Resources.Delete_80_icon_icons_com_57340;
            this.cerrarToolStripMenuItem.Name = "cerrarToolStripMenuItem";
            this.cerrarToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.cerrarToolStripMenuItem.Text = "Salir";
            this.cerrarToolStripMenuItem.Click += new System.EventHandler(this.cerrarToolStripMenuItem_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // Frm_cliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.BackgroundImage = global::proyecto_parqueadero.Properties.Resources.istockphoto_1400891277_612x612;
            this.ClientSize = new System.Drawing.Size(579, 401);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Frm_cliente";
            this.Text = "clientes";
            this.Load += new System.EventHandler(this.Frm_cliente_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lb_nom;
        private System.Windows.Forms.Label lb_tele;
        private System.Windows.Forms.Label lb_ape;
        private System.Windows.Forms.Label lb_correo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Limpiar;
        private System.Windows.Forms.Button btn_Eliminar;
        private System.Windows.Forms.Button btn_Actualizar;
        private System.Windows.Forms.Button btn_Agregar;
        private System.Windows.Forms.TextBox txt_correo;
        private System.Windows.Forms.TextBox txt_ape;
        private System.Windows.Forms.TextBox txt_tele;
        private System.Windows.Forms.TextBox txt_nom;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem iNICIOToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inicioToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cerrarToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txt_ID;
        private System.Windows.Forms.Label lb_ID;
    }
}