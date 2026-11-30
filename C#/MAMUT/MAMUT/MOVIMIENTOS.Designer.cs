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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MOVIMIENTOS));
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtgMovimientos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Chocolate;
            this.label1.Location = new System.Drawing.Point(153, 41);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "MOVIMIENTOS ";
            // 
            // lblId_Movimiento
            // 
            this.lblId_Movimiento.AutoSize = true;
            this.lblId_Movimiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId_Movimiento.Location = new System.Drawing.Point(52, 94);
            this.lblId_Movimiento.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblId_Movimiento.Name = "lblId_Movimiento";
            this.lblId_Movimiento.Size = new System.Drawing.Size(121, 16);
            this.lblId_Movimiento.TabIndex = 1;
            this.lblId_Movimiento.Text = "ID MOVIMIENTO";
            // 
            // lblId_Lote
            // 
            this.lblId_Lote.AutoSize = true;
            this.lblId_Lote.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId_Lote.Location = new System.Drawing.Point(253, 94);
            this.lblId_Lote.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblId_Lote.Name = "lblId_Lote";
            this.lblId_Lote.Size = new System.Drawing.Size(65, 16);
            this.lblId_Lote.TabIndex = 2;
            this.lblId_Lote.Text = "ID LOTE";
            // 
            // lblId_Personal
            // 
            this.lblId_Personal.AutoSize = true;
            this.lblId_Personal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId_Personal.Location = new System.Drawing.Point(52, 150);
            this.lblId_Personal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblId_Personal.Name = "lblId_Personal";
            this.lblId_Personal.Size = new System.Drawing.Size(107, 16);
            this.lblId_Personal.TabIndex = 3;
            this.lblId_Personal.Text = "ID PERSONAL";
            // 
            // lblCantidad_Movimiento
            // 
            this.lblCantidad_Movimiento.AutoSize = true;
            this.lblCantidad_Movimiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad_Movimiento.Location = new System.Drawing.Point(253, 148);
            this.lblCantidad_Movimiento.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCantidad_Movimiento.Name = "lblCantidad_Movimiento";
            this.lblCantidad_Movimiento.Size = new System.Drawing.Size(169, 15);
            this.lblCantidad_Movimiento.TabIndex = 4;
            this.lblCantidad_Movimiento.Text = "CANTIDAD MOVIMIENTO ";
            // 
            // lblFecha_Movimiento
            // 
            this.lblFecha_Movimiento.AutoSize = true;
            this.lblFecha_Movimiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha_Movimiento.Location = new System.Drawing.Point(52, 201);
            this.lblFecha_Movimiento.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFecha_Movimiento.Name = "lblFecha_Movimiento";
            this.lblFecha_Movimiento.Size = new System.Drawing.Size(156, 16);
            this.lblFecha_Movimiento.TabIndex = 5;
            this.lblFecha_Movimiento.Text = "FECHA MOVIMIENTO";
            // 
            // lblTipo_Movimiento
            // 
            this.lblTipo_Movimiento.AutoSize = true;
            this.lblTipo_Movimiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo_Movimiento.Location = new System.Drawing.Point(253, 201);
            this.lblTipo_Movimiento.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTipo_Movimiento.Name = "lblTipo_Movimiento";
            this.lblTipo_Movimiento.Size = new System.Drawing.Size(141, 16);
            this.lblTipo_Movimiento.TabIndex = 6;
            this.lblTipo_Movimiento.Text = "TIPO MOVIMIENTO";
            // 
            // dtgMovimientos
            // 
            this.dtgMovimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgMovimientos.Location = new System.Drawing.Point(32, 335);
            this.dtgMovimientos.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtgMovimientos.Name = "dtgMovimientos";
            this.dtgMovimientos.RowHeadersWidth = 51;
            this.dtgMovimientos.RowTemplate.Height = 24;
            this.dtgMovimientos.Size = new System.Drawing.Size(562, 104);
            this.dtgMovimientos.TabIndex = 7;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.Chocolate;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(40, 287);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(113, 33);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.Location = new System.Drawing.Point(174, 287);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(113, 33);
            this.btnActualizar.TabIndex = 9;
            this.btnActualizar.Text = "ACTUALIZAR";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(310, 287);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(113, 33);
            this.btnLimpiar.TabIndex = 10;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnEliminar.Location = new System.Drawing.Point(440, 287);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(112, 33);
            this.btnEliminar.TabIndex = 11;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // txtId_movimiento
            // 
            this.txtId_movimiento.Location = new System.Drawing.Point(55, 109);
            this.txtId_movimiento.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtId_movimiento.Name = "txtId_movimiento";
            this.txtId_movimiento.Size = new System.Drawing.Size(98, 20);
            this.txtId_movimiento.TabIndex = 12;
            // 
            // txtId_Lote
            // 
            this.txtId_Lote.Location = new System.Drawing.Point(256, 109);
            this.txtId_Lote.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtId_Lote.Name = "txtId_Lote";
            this.txtId_Lote.Size = new System.Drawing.Size(92, 20);
            this.txtId_Lote.TabIndex = 13;
            // 
            // txtId_Personal
            // 
            this.txtId_Personal.Location = new System.Drawing.Point(55, 165);
            this.txtId_Personal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtId_Personal.Name = "txtId_Personal";
            this.txtId_Personal.Size = new System.Drawing.Size(98, 20);
            this.txtId_Personal.TabIndex = 14;
            // 
            // txtCantidad_Movimiento
            // 
            this.txtCantidad_Movimiento.Location = new System.Drawing.Point(255, 165);
            this.txtCantidad_Movimiento.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCantidad_Movimiento.Name = "txtCantidad_Movimiento";
            this.txtCantidad_Movimiento.Size = new System.Drawing.Size(93, 20);
            this.txtCantidad_Movimiento.TabIndex = 15;
            // 
            // cbx_Movimiento
            // 
            this.cbx_Movimiento.FormattingEnabled = true;
            this.cbx_Movimiento.Location = new System.Drawing.Point(256, 225);
            this.cbx_Movimiento.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbx_Movimiento.Name = "cbx_Movimiento";
            this.cbx_Movimiento.Size = new System.Drawing.Size(92, 21);
            this.cbx_Movimiento.TabIndex = 16;
            // 
            // dtcFecha_Movimiento
            // 
            this.dtcFecha_Movimiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtcFecha_Movimiento.Location = new System.Drawing.Point(55, 225);
            this.dtcFecha_Movimiento.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtcFecha_Movimiento.Name = "dtcFecha_Movimiento";
            this.dtcFecha_Movimiento.Size = new System.Drawing.Size(151, 22);
            this.dtcFecha_Movimiento.TabIndex = 17;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, -14);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(763, 467);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // MOVIMIENTOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(762, 450);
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
            this.Controls.Add(this.pictureBox1);
            this.Name = "MOVIMIENTOS";
            this.Text = "MOVIMIENTOS";
            ((System.ComponentModel.ISupportInitialize)(this.dtgMovimientos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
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
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}