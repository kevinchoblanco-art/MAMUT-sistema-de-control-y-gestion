namespace MAMUT
{
    partial class REGISTRO_NUEVO_PERSONAL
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.NOMBRE = new System.Windows.Forms.TextBox();
            this.APELLIDO_P = new System.Windows.Forms.TextBox();
            this.APELLIDO_M = new System.Windows.Forms.TextBox();
            this.USUARIO = new System.Windows.Forms.TextBox();
            this.CONTRASEÑA = new System.Windows.Forms.TextBox();
            this.CARGO = new System.Windows.Forms.ComboBox();
            this.MOSTRAR = new System.Windows.Forms.CheckBox();
            this.ACTIVO = new System.Windows.Forms.CheckBox();
            this.SALIR = new System.Windows.Forms.Button();
            this.GUARDAR = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(137, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "NUEVO PERSONAL";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "NOMBRE:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 127);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "APELLIDO PATERNO:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "APELLIDO MATERNO:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(27, 243);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "CARGO:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(27, 297);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 16);
            this.label6.TabIndex = 5;
            this.label6.Text = "USUARIO:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(30, 343);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 16);
            this.label7.TabIndex = 6;
            this.label7.Text = "CONTRASEÑA";
            // 
            // NOMBRE
            // 
            this.NOMBRE.Location = new System.Drawing.Point(30, 91);
            this.NOMBRE.Name = "NOMBRE";
            this.NOMBRE.Size = new System.Drawing.Size(100, 22);
            this.NOMBRE.TabIndex = 7;
            // 
            // APELLIDO_P
            // 
            this.APELLIDO_P.Location = new System.Drawing.Point(30, 159);
            this.APELLIDO_P.Name = "APELLIDO_P";
            this.APELLIDO_P.Size = new System.Drawing.Size(100, 22);
            this.APELLIDO_P.TabIndex = 8;
            // 
            // APELLIDO_M
            // 
            this.APELLIDO_M.Location = new System.Drawing.Point(30, 212);
            this.APELLIDO_M.Name = "APELLIDO_M";
            this.APELLIDO_M.Size = new System.Drawing.Size(100, 22);
            this.APELLIDO_M.TabIndex = 9;
            // 
            // USUARIO
            // 
            this.USUARIO.Location = new System.Drawing.Point(30, 318);
            this.USUARIO.Name = "USUARIO";
            this.USUARIO.Size = new System.Drawing.Size(100, 22);
            this.USUARIO.TabIndex = 11;
            // 
            // CONTRASEÑA
            // 
            this.CONTRASEÑA.Location = new System.Drawing.Point(33, 376);
            this.CONTRASEÑA.Name = "CONTRASEÑA";
            this.CONTRASEÑA.Size = new System.Drawing.Size(100, 22);
            this.CONTRASEÑA.TabIndex = 12;
            // 
            // CARGO
            // 
            this.CARGO.FormattingEnabled = true;
            this.CARGO.Location = new System.Drawing.Point(30, 263);
            this.CARGO.Name = "CARGO";
            this.CARGO.Size = new System.Drawing.Size(121, 24);
            this.CARGO.TabIndex = 13;
            // 
            // MOSTRAR
            // 
            this.MOSTRAR.AutoSize = true;
            this.MOSTRAR.Location = new System.Drawing.Point(30, 417);
            this.MOSTRAR.Name = "MOSTRAR";
            this.MOSTRAR.Size = new System.Drawing.Size(194, 20);
            this.MOSTRAR.TabIndex = 14;
            this.MOSTRAR.Text = "MOSTRAR CONTRASEÑA";
            this.MOSTRAR.UseVisualStyleBackColor = true;
            this.MOSTRAR.CheckedChanged += new System.EventHandler(this.MOSTRAR_CheckedChanged);
            // 
            // ACTIVO
            // 
            this.ACTIVO.AutoSize = true;
            this.ACTIVO.Location = new System.Drawing.Point(30, 443);
            this.ACTIVO.Name = "ACTIVO";
            this.ACTIVO.Size = new System.Drawing.Size(143, 20);
            this.ACTIVO.TabIndex = 15;
            this.ACTIVO.Text = "ACTIVO INACTIVO";
            this.ACTIVO.UseVisualStyleBackColor = true;
            this.ACTIVO.CheckedChanged += new System.EventHandler(this.ACTIVO_CheckedChanged);
            // 
            // SALIR
            // 
            this.SALIR.Location = new System.Drawing.Point(33, 492);
            this.SALIR.Name = "SALIR";
            this.SALIR.Size = new System.Drawing.Size(107, 36);
            this.SALIR.TabIndex = 16;
            this.SALIR.Text = "SALIR";
            this.SALIR.UseVisualStyleBackColor = true;
            this.SALIR.Click += new System.EventHandler(this.SALIR_Click);
            // 
            // GUARDAR
            // 
            this.GUARDAR.Location = new System.Drawing.Point(255, 492);
            this.GUARDAR.Name = "GUARDAR";
            this.GUARDAR.Size = new System.Drawing.Size(98, 36);
            this.GUARDAR.TabIndex = 17;
            this.GUARDAR.Text = "GUARDAR";
            this.GUARDAR.UseVisualStyleBackColor = true;
            this.GUARDAR.Click += new System.EventHandler(this.GUARDAR_Click);
            // 
            // REGISTRO_NUEVO_PERSONAL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(432, 573);
            this.Controls.Add(this.GUARDAR);
            this.Controls.Add(this.SALIR);
            this.Controls.Add(this.ACTIVO);
            this.Controls.Add(this.MOSTRAR);
            this.Controls.Add(this.CARGO);
            this.Controls.Add(this.CONTRASEÑA);
            this.Controls.Add(this.USUARIO);
            this.Controls.Add(this.APELLIDO_M);
            this.Controls.Add(this.APELLIDO_P);
            this.Controls.Add(this.NOMBRE);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "REGISTRO_NUEVO_PERSONAL";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "REGISTRO_NUEVO_PERSONAL";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox NOMBRE;
        private System.Windows.Forms.TextBox APELLIDO_P;
        private System.Windows.Forms.TextBox APELLIDO_M;
        private System.Windows.Forms.TextBox USUARIO;
        private System.Windows.Forms.TextBox CONTRASEÑA;
        private System.Windows.Forms.ComboBox CARGO;
        private System.Windows.Forms.CheckBox MOSTRAR;
        private System.Windows.Forms.CheckBox ACTIVO;
        private System.Windows.Forms.Button SALIR;
        private System.Windows.Forms.Button GUARDAR;
    }
}