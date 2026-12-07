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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(USUARIOS));
            this.label1 = new System.Windows.Forms.Label();
            this.lbmID_Personal = new System.Windows.Forms.Label();
            this.lbmNombre = new System.Windows.Forms.Label();
            this.lbmApellido_Paterno = new System.Windows.Forms.Label();
            this.lbmApellido_Materno = new System.Windows.Forms.Label();
            this.lbmCargo = new System.Windows.Forms.Label();
            this.lbmUsuario = new System.Windows.Forms.Label();
            this.dtgUsuarios = new System.Windows.Forms.DataGridView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.NUEVO = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgUsuarios)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Chocolate;
            this.label1.Location = new System.Drawing.Point(119, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(216, 47);
            this.label1.TabIndex = 0;
            this.label1.Text = "PERSONAL ";
            // 
            // lbmID_Personal
            // 
            this.lbmID_Personal.AutoSize = true;
            this.lbmID_Personal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbmID_Personal.Location = new System.Drawing.Point(22, 70);
            this.lbmID_Personal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbmID_Personal.Name = "lbmID_Personal";
            this.lbmID_Personal.Size = new System.Drawing.Size(92, 17);
            this.lbmID_Personal.TabIndex = 1;
            this.lbmID_Personal.Text = "ID PERSONAL";
            // 
            // lbmNombre
            // 
            this.lbmNombre.AutoSize = true;
            this.lbmNombre.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbmNombre.Location = new System.Drawing.Point(223, 70);
            this.lbmNombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbmNombre.Name = "lbmNombre";
            this.lbmNombre.Size = new System.Drawing.Size(63, 17);
            this.lbmNombre.TabIndex = 2;
            this.lbmNombre.Text = "NOMBRE";
            // 
            // lbmApellido_Paterno
            // 
            this.lbmApellido_Paterno.AutoSize = true;
            this.lbmApellido_Paterno.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbmApellido_Paterno.Location = new System.Drawing.Point(21, 122);
            this.lbmApellido_Paterno.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbmApellido_Paterno.Name = "lbmApellido_Paterno";
            this.lbmApellido_Paterno.Size = new System.Drawing.Size(132, 17);
            this.lbmApellido_Paterno.TabIndex = 3;
            this.lbmApellido_Paterno.Text = "APELLIDO PATERNO";
            // 
            // lbmApellido_Materno
            // 
            this.lbmApellido_Materno.AutoSize = true;
            this.lbmApellido_Materno.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbmApellido_Materno.Location = new System.Drawing.Point(223, 122);
            this.lbmApellido_Materno.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbmApellido_Materno.Name = "lbmApellido_Materno";
            this.lbmApellido_Materno.Size = new System.Drawing.Size(137, 17);
            this.lbmApellido_Materno.TabIndex = 4;
            this.lbmApellido_Materno.Text = "APELLIDO MATERNO";
            // 
            // lbmCargo
            // 
            this.lbmCargo.AutoSize = true;
            this.lbmCargo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbmCargo.Location = new System.Drawing.Point(23, 179);
            this.lbmCargo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbmCargo.Name = "lbmCargo";
            this.lbmCargo.Size = new System.Drawing.Size(52, 17);
            this.lbmCargo.TabIndex = 5;
            this.lbmCargo.Text = "CARGO";
            // 
            // lbmUsuario
            // 
            this.lbmUsuario.AutoSize = true;
            this.lbmUsuario.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbmUsuario.Location = new System.Drawing.Point(223, 179);
            this.lbmUsuario.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbmUsuario.Name = "lbmUsuario";
            this.lbmUsuario.Size = new System.Drawing.Size(64, 17);
            this.lbmUsuario.TabIndex = 6;
            this.lbmUsuario.Text = "USUARIO";
            // 
            // dtgUsuarios
            // 
            this.dtgUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgUsuarios.Location = new System.Drawing.Point(25, 294);
            this.dtgUsuarios.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtgUsuarios.Name = "dtgUsuarios";
            this.dtgUsuarios.RowHeadersWidth = 51;
            this.dtgUsuarios.RowTemplate.Height = 24;
            this.dtgUsuarios.Size = new System.Drawing.Size(435, 143);
            this.dtgUsuarios.TabIndex = 7;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Gemini_Generated_Image_a2rds9a2rds9a2rd.png");
            this.imageList1.Images.SetKeyName(1, "Gemini_Generated_Image_xegf6zxegf6zxegf.png");
            this.imageList1.Images.SetKeyName(2, "WhatsApp Image 2026-12-03 at 5.39.55 PM (3).png");
            this.imageList1.Images.SetKeyName(3, "Gemini_Generated_Image_jdole6jdole6jdol.png");
            this.imageList1.Images.SetKeyName(4, "Gemini_Generated_Image_ykzjmhykzjmhykzj.png");
            this.imageList1.Images.SetKeyName(5, "WhatsApp Image 2026-12-03 at 5.39.55 PM.png");
            this.imageList1.Images.SetKeyName(6, "WhatsApp Image 2026-12-03 at 5.41.55 PM.png");
            this.imageList1.Images.SetKeyName(7, "WhatsApp Image 2026-12-03 at 7.34.36 PM (3).png");
            this.imageList1.Images.SetKeyName(8, "WhatsApp Image 2026-12-03 at 7.34.36 PM (9).png");
            this.imageList1.Images.SetKeyName(9, "WhatsApp Image 2026-12-03 at 5.40.17 PM.png");
            this.imageList1.Images.SetKeyName(10, "WhatsApp Image 2026-12-03 at 7.34.36 PM (4).png");
            this.imageList1.Images.SetKeyName(11, "Gemini_Generated_Image_a2rds9a2rds9a2rd.png");
            this.imageList1.Images.SetKeyName(12, "Gemini_Generated_Image_xegf6zxegf6zxegf.png");
            this.imageList1.Images.SetKeyName(13, "WhatsApp Image 2026-12-03 at 5.39.55 PM (3).png");
            this.imageList1.Images.SetKeyName(14, "WhatsApp Image 2026-12-03 at 5.41.20 PM.png");
            this.imageList1.Images.SetKeyName(15, "WhatsApp Image 2026-12-03 at 7.34.36 PM (1).png");
            this.imageList1.Images.SetKeyName(16, "WhatsApp Image 2026-12-03 at 7.34.36 PM (7).png");
            this.imageList1.Images.SetKeyName(17, "Gemini_Generated_Image_vtx34svtx34svtx3.png");
            this.imageList1.Images.SetKeyName(18, "WhatsApp Image 2026-12-03 at 5.39.55 PM (1).png");
            this.imageList1.Images.SetKeyName(19, "WhatsApp Image 2026-12-03 at 5.40.32 PM.png");
            this.imageList1.Images.SetKeyName(20, "WhatsApp Image 2026-12-03 at 5.49.27 PM.png");
            this.imageList1.Images.SetKeyName(21, "WhatsApp Image 2026-12-03 at 7.34.36 PM (5).png");
            this.imageList1.Images.SetKeyName(22, "WhatsApp Image 2026-12-03 at 7.34.36 PM.png");
            this.imageList1.Images.SetKeyName(23, "WhatsApp Image 2026-12-03 at 5.39.55 PM (2).png");
            this.imageList1.Images.SetKeyName(24, "WhatsApp Image 2026-12-03 at 5.41.07 PM.png");
            this.imageList1.Images.SetKeyName(25, "WhatsApp Image 2026-12-03 at 7.34.36 PM (2).png");
            this.imageList1.Images.SetKeyName(26, "image_8fb0261e.jpg");
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.Silver;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpiar.ImageIndex = 4;
            this.btnLimpiar.ImageList = this.imageList1;
            this.btnLimpiar.Location = new System.Drawing.Point(502, 336);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnLimpiar.Size = new System.Drawing.Size(161, 28);
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Text = "LIMPIAR ";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.DimGray;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.Color.Snow;
            this.btnActualizar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnActualizar.ImageIndex = 24;
            this.btnActualizar.ImageList = this.imageList1;
            this.btnActualizar.Location = new System.Drawing.Point(502, 368);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnActualizar.Size = new System.Drawing.Size(161, 28);
            this.btnActualizar.TabIndex = 10;
            this.btnActualizar.Text = "ACTUALIZAR";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.SystemColors.Desktop;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnEliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEliminar.ImageIndex = 26;
            this.btnEliminar.ImageList = this.imageList1;
            this.btnEliminar.Location = new System.Drawing.Point(502, 400);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnEliminar.Size = new System.Drawing.Size(161, 28);
            this.btnEliminar.TabIndex = 11;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // lbmContraseña
            // 
            this.lbmContraseña.AutoSize = true;
            this.lbmContraseña.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbmContraseña.Location = new System.Drawing.Point(23, 236);
            this.lbmContraseña.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbmContraseña.Name = "lbmContraseña";
            this.lbmContraseña.Size = new System.Drawing.Size(94, 17);
            this.lbmContraseña.TabIndex = 12;
            this.lbmContraseña.Text = "CONTRASEÑA";
            // 
            // txtId_Persona
            // 
            this.txtId_Persona.Location = new System.Drawing.Point(36, 89);
            this.txtId_Persona.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtId_Persona.Name = "txtId_Persona";
            this.txtId_Persona.Size = new System.Drawing.Size(76, 20);
            this.txtId_Persona.TabIndex = 13;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(236, 89);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(138, 20);
            this.txtNombre.TabIndex = 14;
            // 
            // txtApellido_Paterno
            // 
            this.txtApellido_Paterno.Location = new System.Drawing.Point(36, 141);
            this.txtApellido_Paterno.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtApellido_Paterno.Name = "txtApellido_Paterno";
            this.txtApellido_Paterno.Size = new System.Drawing.Size(151, 20);
            this.txtApellido_Paterno.TabIndex = 15;
            // 
            // txtApellido_Materno
            // 
            this.txtApellido_Materno.Location = new System.Drawing.Point(236, 141);
            this.txtApellido_Materno.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtApellido_Materno.Name = "txtApellido_Materno";
            this.txtApellido_Materno.Size = new System.Drawing.Size(138, 20);
            this.txtApellido_Materno.TabIndex = 16;
            // 
            // cmbCargo
            // 
            this.cmbCargo.FormattingEnabled = true;
            this.cmbCargo.Location = new System.Drawing.Point(36, 198);
            this.cmbCargo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbCargo.Name = "cmbCargo";
            this.cmbCargo.Size = new System.Drawing.Size(151, 21);
            this.cmbCargo.TabIndex = 17;
            // 
            // checactivo
            // 
            this.checactivo.AutoSize = true;
            this.checactivo.BackColor = System.Drawing.Color.Transparent;
            this.checactivo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checactivo.Location = new System.Drawing.Point(226, 229);
            this.checactivo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.checactivo.Name = "checactivo";
            this.checactivo.Size = new System.Drawing.Size(159, 21);
            this.checactivo.TabIndex = 18;
            this.checactivo.Text = "ACTIVO O INACTIVO ";
            this.checactivo.UseVisualStyleBackColor = false;
            this.checactivo.CheckedChanged += new System.EventHandler(this.checactivo_CheckedChanged);
            // 
            // checMostrarContraseña
            // 
            this.checMostrarContraseña.AutoSize = true;
            this.checMostrarContraseña.BackColor = System.Drawing.Color.Transparent;
            this.checMostrarContraseña.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checMostrarContraseña.Location = new System.Drawing.Point(226, 254);
            this.checMostrarContraseña.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.checMostrarContraseña.Name = "checMostrarContraseña";
            this.checMostrarContraseña.Size = new System.Drawing.Size(183, 21);
            this.checMostrarContraseña.TabIndex = 19;
            this.checMostrarContraseña.Text = "MOSTRAR CONTRASEÑA ";
            this.checMostrarContraseña.UseVisualStyleBackColor = false;
            this.checMostrarContraseña.CheckedChanged += new System.EventHandler(this.checMostrarContraseña_CheckedChanged);
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(236, 198);
            this.txtUsuario.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(138, 20);
            this.txtUsuario.TabIndex = 20;
            // 
            // txtContraseña
            // 
            this.txtContraseña.Location = new System.Drawing.Point(37, 255);
            this.txtContraseña.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(150, 20);
            this.txtContraseña.TabIndex = 21;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-13, -38);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(717, 489);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 22;
            this.pictureBox1.TabStop = false;
            // 
            // NUEVO
            // 
            this.NUEVO.BackColor = System.Drawing.Color.Chocolate;
            this.NUEVO.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.NUEVO.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUEVO.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NUEVO.ImageIndex = 6;
            this.NUEVO.ImageList = this.imageList1;
            this.NUEVO.Location = new System.Drawing.Point(502, 302);
            this.NUEVO.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.NUEVO.Name = "NUEVO";
            this.NUEVO.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.NUEVO.Size = new System.Drawing.Size(161, 30);
            this.NUEVO.TabIndex = 23;
            this.NUEVO.Text = "    NUEVO PERSONAL";
            this.NUEVO.UseVisualStyleBackColor = false;
            this.NUEVO.Click += new System.EventHandler(this.NUEVO_Click);
            // 
            // USUARIOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 451);
            this.Controls.Add(this.NUEVO);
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
            this.Controls.Add(this.dtgUsuarios);
            this.Controls.Add(this.lbmUsuario);
            this.Controls.Add(this.lbmCargo);
            this.Controls.Add(this.lbmApellido_Materno);
            this.Controls.Add(this.lbmApellido_Paterno);
            this.Controls.Add(this.lbmNombre);
            this.Controls.Add(this.lbmID_Personal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "USUARIOS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "USUARIOS";
            this.Load += new System.EventHandler(this.USUARIOS_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dtgUsuarios)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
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
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button NUEVO;
    }
}