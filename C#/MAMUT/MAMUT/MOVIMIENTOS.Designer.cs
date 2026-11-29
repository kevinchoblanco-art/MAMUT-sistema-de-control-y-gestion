namespace MAMUT
{
    partial class MOVIMIENTOS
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblId_Movimiento = new System.Windows.Forms.Label();
            this.lblId_Lote = new System.Windows.Forms.Label();
            this.lblId_Personal = new System.Windows.Forms.Label();
            this.lblCantidad_Movimiento = new System.Windows.Forms.Label();
            this.lblFecha_Movimiento = new System.Windows.Forms.Label();
            this.lblTipo_Movimiento = new System.Windows.Forms.Label();
            this.dtgMovimientos = new System.Windows.Forms.DataGridView();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.txtId_movimiento = new System.Windows.Forms.TextBox();
            this.txtId_Lote = new System.Windows.Forms.TextBox();
            this.txtId_Personal = new System.Windows.Forms.TextBox();
            this.txtCantidad_Movimiento = new System.Windows.Forms.TextBox();
            this.cbx_Movimiento = new System.Windows.Forms.ComboBox();
            this.dtcFecha_Movimiento = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dtgMovimientos)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "MOVIMIENTOS ";
            // 
            // lblId_Movimiento
            // 
            this.lblId_Movimiento.AutoSize = true;
            this.lblId_Movimiento.Location = new System.Drawing.Point(43, 85);
            this.lblId_Movimiento.Name = "lblId_Movimiento";
            this.lblId_Movimiento.Size = new System.Drawing.Size(112, 16);
            this.lblId_Movimiento.TabIndex = 1;
            this.lblId_Movimiento.Text = "ID_MOVIMIENTO";
            // 
            // lblId_Lote
            // 
            this.lblId_Lote.AutoSize = true;
            this.lblId_Lote.Location = new System.Drawing.Point(316, 85);
            this.lblId_Lote.Name = "lblId_Lote";
            this.lblId_Lote.Size = new System.Drawing.Size(62, 16);
            this.lblId_Lote.TabIndex = 2;
            this.lblId_Lote.Text = "ID_LOTE";
            // 
            // lblId_Personal
            // 
            this.lblId_Personal.AutoSize = true;
            this.lblId_Personal.Location = new System.Drawing.Point(46, 160);
            this.lblId_Personal.Name = "lblId_Personal";
            this.lblId_Personal.Size = new System.Drawing.Size(100, 16);
            this.lblId_Personal.TabIndex = 3;
            this.lblId_Personal.Text = "ID_PERSONAL";
            // 
            // lblCantidad_Movimiento
            // 
            this.lblCantidad_Movimiento.AutoSize = true;
            this.lblCantidad_Movimiento.Location = new System.Drawing.Point(319, 160);
            this.lblCantidad_Movimiento.Name = "lblCantidad_Movimiento";
            this.lblCantidad_Movimiento.Size = new System.Drawing.Size(171, 16);
            this.lblCantidad_Movimiento.TabIndex = 4;
            this.lblCantidad_Movimiento.Text = "CANTIDAD_MOVIMIENTO ";
            // 
            // lblFecha_Movimiento
            // 
            this.lblFecha_Movimiento.AutoSize = true;
            this.lblFecha_Movimiento.Location = new System.Drawing.Point(46, 234);
            this.lblFecha_Movimiento.Name = "lblFecha_Movimiento";
            this.lblFecha_Movimiento.Size = new System.Drawing.Size(144, 16);
            this.lblFecha_Movimiento.TabIndex = 5;
            this.lblFecha_Movimiento.Text = "FECHA_MOVIMIENTO";
            // 
            // lblTipo_Movimiento
            // 
            this.lblTipo_Movimiento.AutoSize = true;
            this.lblTipo_Movimiento.Location = new System.Drawing.Point(322, 234);
            this.lblTipo_Movimiento.Name = "lblTipo_Movimiento";
            this.lblTipo_Movimiento.Size = new System.Drawing.Size(130, 16);
            this.lblTipo_Movimiento.TabIndex = 6;
            this.lblTipo_Movimiento.Text = "TIPO_MOVIMIENTO";
            // 
            // dtgMovimientos
            // 
            this.dtgMovimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgMovimientos.Location = new System.Drawing.Point(12, 392);
            this.dtgMovimientos.Name = "dtgMovimientos";
            this.dtgMovimientos.RowHeadersWidth = 51;
            this.dtgMovimientos.RowTemplate.Height = 24;
            this.dtgMovimientos.Size = new System.Drawing.Size(634, 150);
            this.dtgMovimientos.TabIndex = 7;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(12, 345);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(145, 345);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(104, 23);
            this.btnActualizar.TabIndex = 9;
            this.btnActualizar.Text = "ACTUALIZAR";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(325, 345);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiar.TabIndex = 10;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(516, 345);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(96, 23);
            this.btnEliminar.TabIndex = 11;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // txtId_movimiento
            // 
            this.txtId_movimiento.Location = new System.Drawing.Point(46, 123);
            this.txtId_movimiento.Name = "txtId_movimiento";
            this.txtId_movimiento.Size = new System.Drawing.Size(100, 22);
            this.txtId_movimiento.TabIndex = 12;
            // 
            // txtId_Lote
            // 
            this.txtId_Lote.Location = new System.Drawing.Point(319, 123);
            this.txtId_Lote.Name = "txtId_Lote";
            this.txtId_Lote.Size = new System.Drawing.Size(100, 22);
            this.txtId_Lote.TabIndex = 13;
            // 
            // txtId_Personal
            // 
            this.txtId_Personal.Location = new System.Drawing.Point(46, 192);
            this.txtId_Personal.Name = "txtId_Personal";
            this.txtId_Personal.Size = new System.Drawing.Size(100, 22);
            this.txtId_Personal.TabIndex = 14;
            // 
            // txtCantidad_Movimiento
            // 
            this.txtCantidad_Movimiento.Location = new System.Drawing.Point(322, 192);
            this.txtCantidad_Movimiento.Name = "txtCantidad_Movimiento";
            this.txtCantidad_Movimiento.Size = new System.Drawing.Size(100, 22);
            this.txtCantidad_Movimiento.TabIndex = 15;
            // 
            // cbx_Movimiento
            // 
            this.cbx_Movimiento.FormattingEnabled = true;
            this.cbx_Movimiento.Location = new System.Drawing.Point(325, 270);
            this.cbx_Movimiento.Name = "cbx_Movimiento";
            this.cbx_Movimiento.Size = new System.Drawing.Size(121, 24);
            this.cbx_Movimiento.TabIndex = 16;
            // 
            // dtcFecha_Movimiento
            // 
            this.dtcFecha_Movimiento.Location = new System.Drawing.Point(49, 271);
            this.dtcFecha_Movimiento.Name = "dtcFecha_Movimiento";
            this.dtcFecha_Movimiento.Size = new System.Drawing.Size(200, 22);
            this.dtcFecha_Movimiento.TabIndex = 17;
            // 
            // MOVIMIENTOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.dtcFecha_Movimiento);
            this.Controls.Add(this.cbx_Movimiento);
            this.Controls.Add(this.txtCantidad_Movimiento);
            this.Controls.Add(this.txtId_Personal);
            this.Controls.Add(this.txtId_Lote);
            this.Controls.Add(this.txtId_movimiento);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.dtgMovimientos);
            this.Controls.Add(this.lblTipo_Movimiento);
            this.Controls.Add(this.lblFecha_Movimiento);
            this.Controls.Add(this.lblCantidad_Movimiento);
            this.Controls.Add(this.lblId_Personal);
            this.Controls.Add(this.lblId_Lote);
            this.Controls.Add(this.lblId_Movimiento);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MOVIMIENTOS";
            this.Text = "MOVIMIENTOS";
            ((System.ComponentModel.ISupportInitialize)(this.dtgMovimientos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblId_Movimiento;
        private System.Windows.Forms.Label lblId_Lote;
        private System.Windows.Forms.Label lblId_Personal;
        private System.Windows.Forms.Label lblCantidad_Movimiento;
        private System.Windows.Forms.Label lblFecha_Movimiento;
        private System.Windows.Forms.Label lblTipo_Movimiento;
        private System.Windows.Forms.DataGridView dtgMovimientos;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TextBox txtId_movimiento;
        private System.Windows.Forms.TextBox txtId_Lote;
        private System.Windows.Forms.TextBox txtId_Personal;
        private System.Windows.Forms.TextBox txtCantidad_Movimiento;
        private System.Windows.Forms.ComboBox cbx_Movimiento;
        private System.Windows.Forms.DateTimePicker dtcFecha_Movimiento;
    }
}