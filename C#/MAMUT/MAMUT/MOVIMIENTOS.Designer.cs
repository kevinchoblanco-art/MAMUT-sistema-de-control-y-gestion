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
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.txtId_movimiento = new System.Windows.Forms.TextBox();
            this.txtId_Lote = new System.Windows.Forms.TextBox();
            this.txtId_Personal = new System.Windows.Forms.TextBox();
            this.txtCantidad_Movimiento = new System.Windows.Forms.TextBox();
            this.cbx_Movimiento = new System.Windows.Forms.ComboBox();
            this.txtFecha_Movimiento = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtgMovimientos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Chocolate;
            this.label1.Location = new System.Drawing.Point(108, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(365, 60);
            this.label1.TabIndex = 0;
            this.label1.Text = "MOVIMIENTOS ";
            // 
            // lblId_Movimiento
            // 
            this.lblId_Movimiento.AutoSize = true;
            this.lblId_Movimiento.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId_Movimiento.Location = new System.Drawing.Point(69, 116);
            this.lblId_Movimiento.Name = "lblId_Movimiento";
            this.lblId_Movimiento.Size = new System.Drawing.Size(143, 23);
            this.lblId_Movimiento.TabIndex = 1;
            this.lblId_Movimiento.Text = "ID MOVIMIENTO";
            // 
            // lblId_Lote
            // 
            this.lblId_Lote.AutoSize = true;
            this.lblId_Lote.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId_Lote.Location = new System.Drawing.Point(337, 116);
            this.lblId_Lote.Name = "lblId_Lote";
            this.lblId_Lote.Size = new System.Drawing.Size(73, 23);
            this.lblId_Lote.TabIndex = 2;
            this.lblId_Lote.Text = "ID LOTE";
            // 
            // lblId_Personal
            // 
            this.lblId_Personal.AutoSize = true;
            this.lblId_Personal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId_Personal.Location = new System.Drawing.Point(69, 185);
            this.lblId_Personal.Name = "lblId_Personal";
            this.lblId_Personal.Size = new System.Drawing.Size(120, 23);
            this.lblId_Personal.TabIndex = 3;
            this.lblId_Personal.Text = "ID PERSONAL";
            // 
            // lblCantidad_Movimiento
            // 
            this.lblCantidad_Movimiento.AutoSize = true;
            this.lblCantidad_Movimiento.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad_Movimiento.Location = new System.Drawing.Point(337, 182);
            this.lblCantidad_Movimiento.Name = "lblCantidad_Movimiento";
            this.lblCantidad_Movimiento.Size = new System.Drawing.Size(219, 23);
            this.lblCantidad_Movimiento.TabIndex = 4;
            this.lblCantidad_Movimiento.Text = "CANTIDAD MOVIMIENTO ";
            // 
            // lblFecha_Movimiento
            // 
            this.lblFecha_Movimiento.AutoSize = true;
            this.lblFecha_Movimiento.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha_Movimiento.Location = new System.Drawing.Point(69, 247);
            this.lblFecha_Movimiento.Name = "lblFecha_Movimiento";
            this.lblFecha_Movimiento.Size = new System.Drawing.Size(179, 23);
            this.lblFecha_Movimiento.TabIndex = 5;
            this.lblFecha_Movimiento.Text = "FECHA MOVIMIENTO";
            // 
            // lblTipo_Movimiento
            // 
            this.lblTipo_Movimiento.AutoSize = true;
            this.lblTipo_Movimiento.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo_Movimiento.Location = new System.Drawing.Point(337, 247);
            this.lblTipo_Movimiento.Name = "lblTipo_Movimiento";
            this.lblTipo_Movimiento.Size = new System.Drawing.Size(163, 23);
            this.lblTipo_Movimiento.TabIndex = 6;
            this.lblTipo_Movimiento.Text = "TIPO MOVIMIENTO";
            // 
            // dtgMovimientos
            // 
            this.dtgMovimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgMovimientos.Location = new System.Drawing.Point(31, 335);
            this.dtgMovimientos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgMovimientos.Name = "dtgMovimientos";
            this.dtgMovimientos.RowHeadersWidth = 51;
            this.dtgMovimientos.RowTemplate.Height = 24;
            this.dtgMovimientos.Size = new System.Drawing.Size(668, 194);
            this.dtgMovimientos.TabIndex = 7;
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.Location = new System.Drawing.Point(751, 398);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(219, 41);
            this.btnActualizar.TabIndex = 9;
            this.btnActualizar.Text = "ACTUALIZAR";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(751, 443);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(219, 41);
            this.btnLimpiar.TabIndex = 10;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnEliminar.Location = new System.Drawing.Point(751, 489);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(219, 41);
            this.btnEliminar.TabIndex = 11;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // txtId_movimiento
            // 
            this.txtId_movimiento.Location = new System.Drawing.Point(73, 134);
            this.txtId_movimiento.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtId_movimiento.Name = "txtId_movimiento";
            this.txtId_movimiento.Size = new System.Drawing.Size(129, 22);
            this.txtId_movimiento.TabIndex = 12;
            // 
            // txtId_Lote
            // 
            this.txtId_Lote.Location = new System.Drawing.Point(341, 134);
            this.txtId_Lote.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtId_Lote.Name = "txtId_Lote";
            this.txtId_Lote.Size = new System.Drawing.Size(121, 22);
            this.txtId_Lote.TabIndex = 13;
            // 
            // txtId_Personal
            // 
            this.txtId_Personal.Location = new System.Drawing.Point(73, 203);
            this.txtId_Personal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtId_Personal.Name = "txtId_Personal";
            this.txtId_Personal.Size = new System.Drawing.Size(129, 22);
            this.txtId_Personal.TabIndex = 14;
            // 
            // txtCantidad_Movimiento
            // 
            this.txtCantidad_Movimiento.Location = new System.Drawing.Point(340, 203);
            this.txtCantidad_Movimiento.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCantidad_Movimiento.Name = "txtCantidad_Movimiento";
            this.txtCantidad_Movimiento.Size = new System.Drawing.Size(123, 22);
            this.txtCantidad_Movimiento.TabIndex = 15;
            // 
            // cbx_Movimiento
            // 
            this.cbx_Movimiento.FormattingEnabled = true;
            this.cbx_Movimiento.Location = new System.Drawing.Point(341, 277);
            this.cbx_Movimiento.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_Movimiento.Name = "cbx_Movimiento";
            this.cbx_Movimiento.Size = new System.Drawing.Size(121, 24);
            this.cbx_Movimiento.TabIndex = 16;
            this.cbx_Movimiento.SelectedIndexChanged += new System.EventHandler(this.cbx_Movimiento_SelectedIndexChanged);
            // 
            // txtFecha_Movimiento
            // 
            this.txtFecha_Movimiento.Location = new System.Drawing.Point(73, 279);
            this.txtFecha_Movimiento.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtFecha_Movimiento.Name = "txtFecha_Movimiento";
            this.txtFecha_Movimiento.Size = new System.Drawing.Size(129, 22);
            this.txtFecha_Movimiento.TabIndex = 19;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(3, -60);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1020, 624);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // MOVIMIENTOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1016, 554);
            this.Controls.Add(this.txtFecha_Movimiento);
            this.Controls.Add(this.cbx_Movimiento);
            this.Controls.Add(this.txtCantidad_Movimiento);
            this.Controls.Add(this.txtId_Personal);
            this.Controls.Add(this.txtId_Lote);
            this.Controls.Add(this.txtId_movimiento);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.dtgMovimientos);
            this.Controls.Add(this.lblTipo_Movimiento);
            this.Controls.Add(this.lblFecha_Movimiento);
            this.Controls.Add(this.lblCantidad_Movimiento);
            this.Controls.Add(this.lblId_Personal);
            this.Controls.Add(this.lblId_Lote);
            this.Controls.Add(this.lblId_Movimiento);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(4);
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
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TextBox txtId_movimiento;
        private System.Windows.Forms.TextBox txtId_Lote;
        private System.Windows.Forms.TextBox txtId_Personal;
        private System.Windows.Forms.TextBox txtCantidad_Movimiento;
        private System.Windows.Forms.ComboBox cbx_Movimiento;
        private System.Windows.Forms.TextBox txtFecha_Movimiento;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}