namespace vistas.Formularios
{
    partial class frmMantenimientoZapatos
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gbRegistrarProductosAlmacen = new System.Windows.Forms.GroupBox();
            this.dgvRegistrarProductosAlmacen = new System.Windows.Forms.DataGridView();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAñadirImagen = new System.Windows.Forms.Button();
            this.pbZapato = new System.Windows.Forms.PictureBox();
            this.gbRegistrarInfoZapato = new System.Windows.Forms.GroupBox();
            this.dtpRegistrarFechaIngreso = new System.Windows.Forms.DateTimePicker();
            this.cbRegistrarCategoria = new System.Windows.Forms.ComboBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblIngreso = new System.Windows.Forms.Label();
            this.txtRegistrarPrecio = new System.Windows.Forms.TextBox();
            this.lblPrecio2 = new System.Windows.Forms.Label();
            this.txtRegistrarNombreZapato = new System.Windows.Forms.TextBox();
            this.lblNombreZapato1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gbActualizarProductosAlmacen = new System.Windows.Forms.GroupBox();
            this.dgvActualizarProductosAlmacen = new System.Windows.Forms.DataGridView();
            this.BtnActualizarRegistro = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.gbActualizarInfoZapato = new System.Windows.Forms.GroupBox();
            this.cbActualizarCategoria = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpActualizarFechaIngreso = new System.Windows.Forms.DateTimePicker();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtActualizarPrecio = new System.Windows.Forms.TextBox();
            this.txtActualizarNombreZapato = new System.Windows.Forms.TextBox();
            this.lblZapatoNombre = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.gbRegistrarProductosAlmacen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistrarProductosAlmacen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbZapato)).BeginInit();
            this.gbRegistrarInfoZapato.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.gbActualizarProductosAlmacen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActualizarProductosAlmacen)).BeginInit();
            this.gbActualizarInfoZapato.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(886, 506);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.gbRegistrarProductosAlmacen);
            this.tabPage1.Controls.Add(this.btnEliminar);
            this.tabPage1.Controls.Add(this.btnRegistrar);
            this.tabPage1.Controls.Add(this.btnAñadirImagen);
            this.tabPage1.Controls.Add(this.pbZapato);
            this.tabPage1.Controls.Add(this.gbRegistrarInfoZapato);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(878, 480);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Registrar Zapatos";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // gbRegistrarProductosAlmacen
            // 
            this.gbRegistrarProductosAlmacen.Controls.Add(this.dgvRegistrarProductosAlmacen);
            this.gbRegistrarProductosAlmacen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbRegistrarProductosAlmacen.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRegistrarProductosAlmacen.Location = new System.Drawing.Point(3, 319);
            this.gbRegistrarProductosAlmacen.Name = "gbRegistrarProductosAlmacen";
            this.gbRegistrarProductosAlmacen.Size = new System.Drawing.Size(872, 158);
            this.gbRegistrarProductosAlmacen.TabIndex = 13;
            this.gbRegistrarProductosAlmacen.TabStop = false;
            this.gbRegistrarProductosAlmacen.Text = "Productos de Almacen";
            // 
            // dgvRegistrarProductosAlmacen
            // 
            this.dgvRegistrarProductosAlmacen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRegistrarProductosAlmacen.Location = new System.Drawing.Point(8, 19);
            this.dgvRegistrarProductosAlmacen.Name = "dgvRegistrarProductosAlmacen";
            this.dgvRegistrarProductosAlmacen.Size = new System.Drawing.Size(858, 133);
            this.dgvRegistrarProductosAlmacen.TabIndex = 0;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(639, 290);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnEliminar.TabIndex = 12;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(639, 261);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(75, 23);
            this.btnRegistrar.TabIndex = 11;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnAñadirImagen
            // 
            this.btnAñadirImagen.Location = new System.Drawing.Point(628, 227);
            this.btnAñadirImagen.Name = "btnAñadirImagen";
            this.btnAñadirImagen.Size = new System.Drawing.Size(112, 28);
            this.btnAñadirImagen.TabIndex = 10;
            this.btnAñadirImagen.Text = "Añadir Imagen";
            this.btnAñadirImagen.UseVisualStyleBackColor = true;
            // 
            // pbZapato
            // 
            this.pbZapato.Location = new System.Drawing.Point(558, 8);
            this.pbZapato.Name = "pbZapato";
            this.pbZapato.Size = new System.Drawing.Size(282, 213);
            this.pbZapato.TabIndex = 9;
            this.pbZapato.TabStop = false;
            // 
            // gbRegistrarInfoZapato
            // 
            this.gbRegistrarInfoZapato.Controls.Add(this.dtpRegistrarFechaIngreso);
            this.gbRegistrarInfoZapato.Controls.Add(this.cbRegistrarCategoria);
            this.gbRegistrarInfoZapato.Controls.Add(this.lblCategoria);
            this.gbRegistrarInfoZapato.Controls.Add(this.lblIngreso);
            this.gbRegistrarInfoZapato.Controls.Add(this.txtRegistrarPrecio);
            this.gbRegistrarInfoZapato.Controls.Add(this.lblPrecio2);
            this.gbRegistrarInfoZapato.Controls.Add(this.txtRegistrarNombreZapato);
            this.gbRegistrarInfoZapato.Controls.Add(this.lblNombreZapato1);
            this.gbRegistrarInfoZapato.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRegistrarInfoZapato.Location = new System.Drawing.Point(8, 8);
            this.gbRegistrarInfoZapato.Name = "gbRegistrarInfoZapato";
            this.gbRegistrarInfoZapato.Size = new System.Drawing.Size(442, 229);
            this.gbRegistrarInfoZapato.TabIndex = 0;
            this.gbRegistrarInfoZapato.TabStop = false;
            this.gbRegistrarInfoZapato.Text = "Info.Zapato";
            // 
            // dtpRegistrarFechaIngreso
            // 
            this.dtpRegistrarFechaIngreso.Location = new System.Drawing.Point(161, 128);
            this.dtpRegistrarFechaIngreso.Name = "dtpRegistrarFechaIngreso";
            this.dtpRegistrarFechaIngreso.Size = new System.Drawing.Size(232, 20);
            this.dtpRegistrarFechaIngreso.TabIndex = 8;
            // 
            // cbRegistrarCategoria
            // 
            this.cbRegistrarCategoria.FormattingEnabled = true;
            this.cbRegistrarCategoria.Location = new System.Drawing.Point(161, 179);
            this.cbRegistrarCategoria.Name = "cbRegistrarCategoria";
            this.cbRegistrarCategoria.Size = new System.Drawing.Size(232, 21);
            this.cbRegistrarCategoria.TabIndex = 7;
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(16, 182);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(65, 13);
            this.lblCategoria.TabIndex = 6;
            this.lblCategoria.Text = "Categoria:";
            // 
            // lblIngreso
            // 
            this.lblIngreso.AutoSize = true;
            this.lblIngreso.Location = new System.Drawing.Point(16, 134);
            this.lblIngreso.Name = "lblIngreso";
            this.lblIngreso.Size = new System.Drawing.Size(110, 13);
            this.lblIngreso.TabIndex = 4;
            this.lblIngreso.Text = "Fecha de Ingreso:";
            // 
            // txtRegistrarPrecio
            // 
            this.txtRegistrarPrecio.Location = new System.Drawing.Point(161, 79);
            this.txtRegistrarPrecio.Name = "txtRegistrarPrecio";
            this.txtRegistrarPrecio.Size = new System.Drawing.Size(232, 20);
            this.txtRegistrarPrecio.TabIndex = 3;
            // 
            // lblPrecio2
            // 
            this.lblPrecio2.AutoSize = true;
            this.lblPrecio2.Location = new System.Drawing.Point(16, 86);
            this.lblPrecio2.Name = "lblPrecio2";
            this.lblPrecio2.Size = new System.Drawing.Size(47, 13);
            this.lblPrecio2.TabIndex = 2;
            this.lblPrecio2.Text = "Precio:";
            this.lblPrecio2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtRegistrarNombreZapato
            // 
            this.txtRegistrarNombreZapato.Location = new System.Drawing.Point(161, 30);
            this.txtRegistrarNombreZapato.Name = "txtRegistrarNombreZapato";
            this.txtRegistrarNombreZapato.Size = new System.Drawing.Size(232, 20);
            this.txtRegistrarNombreZapato.TabIndex = 1;
            this.txtRegistrarNombreZapato.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // lblNombreZapato1
            // 
            this.lblNombreZapato1.AutoSize = true;
            this.lblNombreZapato1.Location = new System.Drawing.Point(16, 30);
            this.lblNombreZapato1.Name = "lblNombreZapato1";
            this.lblNombreZapato1.Size = new System.Drawing.Size(119, 13);
            this.lblNombreZapato1.TabIndex = 0;
            this.lblNombreZapato1.Text = "Nombre del Zapato:";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.gbActualizarProductosAlmacen);
            this.tabPage2.Controls.Add(this.BtnActualizarRegistro);
            this.tabPage2.Controls.Add(this.btnBuscar);
            this.tabPage2.Controls.Add(this.txtBuscar);
            this.tabPage2.Controls.Add(this.lblBuscar);
            this.tabPage2.Controls.Add(this.gbActualizarInfoZapato);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(878, 480);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Actualizar informacion";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // gbActualizarProductosAlmacen
            // 
            this.gbActualizarProductosAlmacen.Controls.Add(this.dgvActualizarProductosAlmacen);
            this.gbActualizarProductosAlmacen.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbActualizarProductosAlmacen.Location = new System.Drawing.Point(14, 301);
            this.gbActualizarProductosAlmacen.Name = "gbActualizarProductosAlmacen";
            this.gbActualizarProductosAlmacen.Size = new System.Drawing.Size(843, 171);
            this.gbActualizarProductosAlmacen.TabIndex = 5;
            this.gbActualizarProductosAlmacen.TabStop = false;
            this.gbActualizarProductosAlmacen.Text = "Productos de Alamacen";
            // 
            // dgvActualizarProductosAlmacen
            // 
            this.dgvActualizarProductosAlmacen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActualizarProductosAlmacen.Location = new System.Drawing.Point(3, 16);
            this.dgvActualizarProductosAlmacen.Name = "dgvActualizarProductosAlmacen";
            this.dgvActualizarProductosAlmacen.Size = new System.Drawing.Size(818, 150);
            this.dgvActualizarProductosAlmacen.TabIndex = 0;
            // 
            // BtnActualizarRegistro
            // 
            this.BtnActualizarRegistro.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnActualizarRegistro.Location = new System.Drawing.Point(512, 213);
            this.BtnActualizarRegistro.Name = "BtnActualizarRegistro";
            this.BtnActualizarRegistro.Size = new System.Drawing.Size(264, 49);
            this.BtnActualizarRegistro.TabIndex = 4;
            this.BtnActualizarRegistro.Text = "Actualizar Registro";
            this.BtnActualizarRegistro.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(746, 43);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(89, 30);
            this.btnBuscar.TabIndex = 3;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(471, 53);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(244, 20);
            this.txtBuscar.TabIndex = 2;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscar.Location = new System.Drawing.Point(468, 35);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(51, 15);
            this.lblBuscar.TabIndex = 1;
            this.lblBuscar.Text = "Buscar";
            // 
            // gbActualizarInfoZapato
            // 
            this.gbActualizarInfoZapato.Controls.Add(this.cbActualizarCategoria);
            this.gbActualizarInfoZapato.Controls.Add(this.label1);
            this.gbActualizarInfoZapato.Controls.Add(this.dtpActualizarFechaIngreso);
            this.gbActualizarInfoZapato.Controls.Add(this.lblFecha);
            this.gbActualizarInfoZapato.Controls.Add(this.lblPrecio);
            this.gbActualizarInfoZapato.Controls.Add(this.txtActualizarPrecio);
            this.gbActualizarInfoZapato.Controls.Add(this.txtActualizarNombreZapato);
            this.gbActualizarInfoZapato.Controls.Add(this.lblZapatoNombre);
            this.gbActualizarInfoZapato.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbActualizarInfoZapato.Location = new System.Drawing.Point(8, 8);
            this.gbActualizarInfoZapato.Name = "gbActualizarInfoZapato";
            this.gbActualizarInfoZapato.Size = new System.Drawing.Size(389, 259);
            this.gbActualizarInfoZapato.TabIndex = 0;
            this.gbActualizarInfoZapato.TabStop = false;
            this.gbActualizarInfoZapato.Text = "Info. Zapato";
            // 
            // cbActualizarCategoria
            // 
            this.cbActualizarCategoria.FormattingEnabled = true;
            this.cbActualizarCategoria.Location = new System.Drawing.Point(149, 197);
            this.cbActualizarCategoria.Name = "cbActualizarCategoria";
            this.cbActualizarCategoria.Size = new System.Drawing.Size(219, 21);
            this.cbActualizarCategoria.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 205);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Categoria:";
            // 
            // dtpActualizarFechaIngreso
            // 
            this.dtpActualizarFechaIngreso.Location = new System.Drawing.Point(149, 134);
            this.dtpActualizarFechaIngreso.Name = "dtpActualizarFechaIngreso";
            this.dtpActualizarFechaIngreso.Size = new System.Drawing.Size(219, 20);
            this.dtpActualizarFechaIngreso.TabIndex = 6;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(24, 141);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(119, 13);
            this.lblFecha.TabIndex = 5;
            this.lblFecha.Text = "Fecha de Registro :";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(24, 81);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(47, 13);
            this.lblPrecio.TabIndex = 4;
            this.lblPrecio.Text = "Precio:";
            // 
            // txtActualizarPrecio
            // 
            this.txtActualizarPrecio.Location = new System.Drawing.Point(149, 81);
            this.txtActualizarPrecio.Name = "txtActualizarPrecio";
            this.txtActualizarPrecio.Size = new System.Drawing.Size(219, 20);
            this.txtActualizarPrecio.TabIndex = 2;
            // 
            // txtActualizarNombreZapato
            // 
            this.txtActualizarNombreZapato.Location = new System.Drawing.Point(149, 27);
            this.txtActualizarNombreZapato.Name = "txtActualizarNombreZapato";
            this.txtActualizarNombreZapato.Size = new System.Drawing.Size(219, 20);
            this.txtActualizarNombreZapato.TabIndex = 1;
            // 
            // lblZapatoNombre
            // 
            this.lblZapatoNombre.AutoSize = true;
            this.lblZapatoNombre.Location = new System.Drawing.Point(24, 27);
            this.lblZapatoNombre.Name = "lblZapatoNombre";
            this.lblZapatoNombre.Size = new System.Drawing.Size(119, 13);
            this.lblZapatoNombre.TabIndex = 0;
            this.lblZapatoNombre.Text = "Nombre del Zapato:";
            // 
            // frmMantenimientoZapatos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(886, 506);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmMantenimientoZapatos";
            this.Text = "frmMantenimientoZapatos";
            this.Load += new System.EventHandler(this.frmMantenimientoZapatos_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.gbRegistrarProductosAlmacen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistrarProductosAlmacen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbZapato)).EndInit();
            this.gbRegistrarInfoZapato.ResumeLayout(false);
            this.gbRegistrarInfoZapato.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.gbActualizarProductosAlmacen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActualizarProductosAlmacen)).EndInit();
            this.gbActualizarInfoZapato.ResumeLayout(false);
            this.gbActualizarInfoZapato.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox gbActualizarInfoZapato;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox txtActualizarPrecio;
        private System.Windows.Forms.TextBox txtActualizarNombreZapato;
        private System.Windows.Forms.Label lblZapatoNombre;
        private System.Windows.Forms.DateTimePicker dtpActualizarFechaIngreso;
        private System.Windows.Forms.Button BtnActualizarRegistro;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.ComboBox cbActualizarCategoria;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbRegistrarInfoZapato;
        private System.Windows.Forms.GroupBox gbActualizarProductosAlmacen;
        private System.Windows.Forms.DataGridView dgvActualizarProductosAlmacen;
        private System.Windows.Forms.TextBox txtRegistrarNombreZapato;
        private System.Windows.Forms.Label lblNombreZapato1;
        private System.Windows.Forms.Label lblPrecio2;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblIngreso;
        private System.Windows.Forms.TextBox txtRegistrarPrecio;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAñadirImagen;
        private System.Windows.Forms.PictureBox pbZapato;
        private System.Windows.Forms.DateTimePicker dtpRegistrarFechaIngreso;
        private System.Windows.Forms.ComboBox cbRegistrarCategoria;
        private System.Windows.Forms.GroupBox gbRegistrarProductosAlmacen;
        private System.Windows.Forms.DataGridView dgvRegistrarProductosAlmacen;
    }
}