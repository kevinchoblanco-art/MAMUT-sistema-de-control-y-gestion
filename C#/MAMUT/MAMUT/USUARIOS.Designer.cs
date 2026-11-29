namespace MAMUT
{
    partial class USUARIOS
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
            this.lbmID_Personal = new System.Windows.Forms.Label();
            this.lbmNombre = new System.Windows.Forms.Label();
            this.lbmApellido_Paterno = new System.Windows.Forms.Label();
            this.lbmApellido_Materno = new System.Windows.Forms.Label();
            this.lbmCargo = new System.Windows.Forms.Label();
            this.lbmUsuario = new System.Windows.Forms.Label();
            this.dtgUsuarios = new System.Windows.Forms.DataGridView();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.lbmContraseña = new System.Windows.Forms.Label();
            this.txtId_Persona = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellido_Paterno = new System.Windows.Forms.TextBox();
            this.txtApellido_Materno = new System.Windows.Forms.TextBox();
            this.cmbCargo = new System.Windows.Forms.ComboBox();
            this.checactivo = new System.Windows.Forms.CheckBox();
            this.checMostrarContraseña = new System.Windows.Forms.CheckBox();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtgUsuarios)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(343, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "PERSONAL ";
            // 
            // lbmID_Personal
            // 
            this.lbmID_Personal.AutoSize = true;
            this.lbmID_Personal.Location = new System.Drawing.Point(30, 48);
            this.lbmID_Personal.Name = "lbmID_Personal";
            this.lbmID_Personal.Size = new System.Drawing.Size(103, 16);
            this.lbmID_Personal.TabIndex = 1;
            this.lbmID_Personal.Text = "ID_PERSONAL:";
            // 
            // lbmNombre
            // 
            this.lbmNombre.AutoSize = true;
            this.lbmNombre.Location = new System.Drawing.Point(269, 48);
            this.lbmNombre.Name = "lbmNombre";
            this.lbmNombre.Size = new System.Drawing.Size(69, 16);
            this.lbmNombre.TabIndex = 2;
            this.lbmNombre.Text = "NOMBRE:";
            // 
            // lbmApellido_Paterno
            // 
            this.lbmApellido_Paterno.AutoSize = true;
            this.lbmApellido_Paterno.Location = new System.Drawing.Point(30, 110);
            this.lbmApellido_Paterno.Name = "lbmApellido_Paterno";
            this.lbmApellido_Paterno.Size = new System.Drawing.Size(147, 16);
            this.lbmApellido_Paterno.TabIndex = 3;
            this.lbmApellido_Paterno.Text = "APELLIDO_PATERNO:";
            // 
            // lbmApellido_Materno
            // 
            this.lbmApellido_Materno.AutoSize = true;
            this.lbmApellido_Materno.Location = new System.Drawing.Point(269, 110);
            this.lbmApellido_Materno.Name = "lbmApellido_Materno";
            this.lbmApellido_Materno.Size = new System.Drawing.Size(149, 16);
            this.lbmApellido_Materno.TabIndex = 4;
            this.lbmApellido_Materno.Text = "APELLIDO_MATERNO:";
            // 
            // lbmCargo
            // 
            this.lbmCargo.AutoSize = true;
            this.lbmCargo.Location = new System.Drawing.Point(30, 175);
            this.lbmCargo.Name = "lbmCargo";
            this.lbmCargo.Size = new System.Drawing.Size(58, 16);
            this.lbmCargo.TabIndex = 5;
            this.lbmCargo.Text = "CARGO:";
            // 
            // lbmUsuario
            // 
            this.lbmUsuario.AutoSize = true;
            this.lbmUsuario.Location = new System.Drawing.Point(269, 175);
            this.lbmUsuario.Name = "lbmUsuario";
            this.lbmUsuario.Size = new System.Drawing.Size(71, 16);
            this.lbmUsuario.TabIndex = 6;
            this.lbmUsuario.Text = "USUARIO:";
            // 
            // dtgUsuarios
            // 
            this.dtgUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgUsuarios.Location = new System.Drawing.Point(33, 389);
            this.dtgUsuarios.Name = "dtgUsuarios";
            this.dtgUsuarios.RowHeadersWidth = 51;
            this.dtgUsuarios.RowTemplate.Height = 24;
            this.dtgUsuarios.Size = new System.Drawing.Size(672, 150);
            this.dtgUsuarios.TabIndex = 7;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(33, 350);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(198, 350);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Text = "LIMPIAR ";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(332, 350);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(105, 23);
            this.btnActualizar.TabIndex = 10;
            this.btnActualizar.Text = "ACTUALIZAR";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(487, 350);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(83, 23);
            this.btnEliminar.TabIndex = 11;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // lbmContraseña
            // 
            this.lbmContraseña.AutoSize = true;
            this.lbmContraseña.Location = new System.Drawing.Point(30, 254);
            this.lbmContraseña.Name = "lbmContraseña";
            this.lbmContraseña.Size = new System.Drawing.Size(104, 16);
            this.lbmContraseña.TabIndex = 12;
            this.lbmContraseña.Text = "CONTRASEÑA:";
            // 
            // txtId_Persona
            // 
            this.txtId_Persona.Location = new System.Drawing.Point(33, 85);
            this.txtId_Persona.Name = "txtId_Persona";
            this.txtId_Persona.Size = new System.Drawing.Size(100, 22);
            this.txtId_Persona.TabIndex = 13;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(272, 85);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 22);
            this.txtNombre.TabIndex = 14;
            // 
            // txtApellido_Paterno
            // 
            this.txtApellido_Paterno.Location = new System.Drawing.Point(33, 144);
            this.txtApellido_Paterno.Name = "txtApellido_Paterno";
            this.txtApellido_Paterno.Size = new System.Drawing.Size(100, 22);
            this.txtApellido_Paterno.TabIndex = 15;
            // 
            // txtApellido_Materno
            // 
            this.txtApellido_Materno.Location = new System.Drawing.Point(272, 144);
            this.txtApellido_Materno.Name = "txtApellido_Materno";
            this.txtApellido_Materno.Size = new System.Drawing.Size(100, 22);
            this.txtApellido_Materno.TabIndex = 16;
            // 
            // cmbCargo
            // 
            this.cmbCargo.FormattingEnabled = true;
            this.cmbCargo.Location = new System.Drawing.Point(33, 208);
            this.cmbCargo.Name = "cmbCargo";
            this.cmbCargo.Size = new System.Drawing.Size(121, 24);
            this.cmbCargo.TabIndex = 17;
            // 
            // checactivo
            // 
            this.checactivo.AutoSize = true;
            this.checactivo.Location = new System.Drawing.Point(272, 254);
            this.checactivo.Name = "checactivo";
            this.checactivo.Size = new System.Drawing.Size(159, 20);
            this.checactivo.TabIndex = 18;
            this.checactivo.Text = "ACTIVO O INACTIVO ";
            this.checactivo.UseVisualStyleBackColor = true;
            this.checactivo.CheckedChanged += new System.EventHandler(this.checactivo_CheckedChanged);
            // 
            // checMostrarContraseña
            // 
            this.checMostrarContraseña.AutoSize = true;
            this.checMostrarContraseña.Location = new System.Drawing.Point(272, 292);
            this.checMostrarContraseña.Name = "checMostrarContraseña";
            this.checMostrarContraseña.Size = new System.Drawing.Size(197, 20);
            this.checMostrarContraseña.TabIndex = 19;
            this.checMostrarContraseña.Text = "MOSTRAR CONTRASEÑA ";
            this.checMostrarContraseña.UseVisualStyleBackColor = true;
            this.checMostrarContraseña.CheckedChanged += new System.EventHandler(this.checMostrarContraseña_CheckedChanged);
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(272, 210);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(100, 22);
            this.txtUsuario.TabIndex = 20;
            // 
            // txtContraseña
            // 
            this.txtContraseña.Location = new System.Drawing.Point(33, 292);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(100, 22);
            this.txtContraseña.TabIndex = 21;
            // 
            // USUARIOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 551);
            this.Controls.Add(this.txtContraseña);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.checMostrarContraseña);
            this.Controls.Add(this.checactivo);
            this.Controls.Add(this.cmbCargo);
            this.Controls.Add(this.txtApellido_Materno);
            this.Controls.Add(this.txtApellido_Paterno);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtId_Persona);
            this.Controls.Add(this.lbmContraseña);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.dtgUsuarios);
            this.Controls.Add(this.lbmUsuario);
            this.Controls.Add(this.lbmCargo);
            this.Controls.Add(this.lbmApellido_Materno);
            this.Controls.Add(this.lbmApellido_Paterno);
            this.Controls.Add(this.lbmNombre);
            this.Controls.Add(this.lbmID_Personal);
            this.Controls.Add(this.label1);
            this.Name = "USUARIOS";
            this.Text = "USUARIOS";
            ((System.ComponentModel.ISupportInitialize)(this.dtgUsuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbmID_Personal;
        private System.Windows.Forms.Label lbmNombre;
        private System.Windows.Forms.Label lbmApellido_Paterno;
        private System.Windows.Forms.Label lbmApellido_Materno;
        private System.Windows.Forms.Label lbmCargo;
        private System.Windows.Forms.Label lbmUsuario;
        private System.Windows.Forms.DataGridView dtgUsuarios;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label lbmContraseña;
        private System.Windows.Forms.TextBox txtId_Persona;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido_Paterno;
        private System.Windows.Forms.TextBox txtApellido_Materno;
        private System.Windows.Forms.ComboBox cmbCargo;
        private System.Windows.Forms.CheckBox checactivo;
        private System.Windows.Forms.CheckBox checMostrarContraseña;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtContraseña;
    }
}