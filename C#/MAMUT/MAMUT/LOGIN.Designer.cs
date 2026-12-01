namespace MAMUT
{
    partial class LOGIN
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LOGIN));
            this.textUSUARIO = new System.Windows.Forms.TextBox();
            this.textCLAVE = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.INGRESAR = new System.Windows.Forms.Button();
            this.SALIR = new System.Windows.Forms.Button();
            this.checkCLAVE = new System.Windows.Forms.CheckBox();
            this.LIMPIAR = new System.Windows.Forms.Button();
            this.MOST_OCULT = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // textUSUARIO
            // 
            this.textUSUARIO.Location = new System.Drawing.Point(641, 270);
            this.textUSUARIO.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textUSUARIO.Name = "textUSUARIO";
            this.textUSUARIO.Size = new System.Drawing.Size(303, 22);
            this.textUSUARIO.TabIndex = 2;
            this.textUSUARIO.TextChanged += new System.EventHandler(this.textUSUARIO_TextChanged);
            // 
            // textCLAVE
            // 
            this.textCLAVE.Location = new System.Drawing.Point(641, 329);
            this.textCLAVE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textCLAVE.Name = "textCLAVE";
            this.textCLAVE.Size = new System.Drawing.Size(303, 22);
            this.textCLAVE.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(637, 250);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "USUARIO";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(637, 309);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "CONTRASEÑA";
            // 
            // INGRESAR
            // 
            this.INGRESAR.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.INGRESAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.INGRESAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.INGRESAR.ForeColor = System.Drawing.SystemColors.Control;
            this.INGRESAR.Location = new System.Drawing.Point(782, 473);
            this.INGRESAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.INGRESAR.Name = "INGRESAR";
            this.INGRESAR.Size = new System.Drawing.Size(143, 32);
            this.INGRESAR.TabIndex = 6;
            this.INGRESAR.Text = "INGRESAR";
            this.INGRESAR.UseVisualStyleBackColor = false;
            this.INGRESAR.Click += new System.EventHandler(this.INGRESAR_Click);
            // 
            // SALIR
            // 
            this.SALIR.BackColor = System.Drawing.Color.Chocolate;
            this.SALIR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SALIR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SALIR.Location = new System.Drawing.Point(617, 473);
            this.SALIR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.SALIR.Name = "SALIR";
            this.SALIR.Size = new System.Drawing.Size(143, 32);
            this.SALIR.TabIndex = 7;
            this.SALIR.Text = "SALIR";
            this.SALIR.UseVisualStyleBackColor = false;
            this.SALIR.Click += new System.EventHandler(this.SALIR_Click);
            // 
            // checkCLAVE
            // 
            this.checkCLAVE.AutoSize = true;
            this.checkCLAVE.Location = new System.Drawing.Point(692, 361);
            this.checkCLAVE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkCLAVE.Name = "checkCLAVE";
            this.checkCLAVE.Size = new System.Drawing.Size(18, 17);
            this.checkCLAVE.TabIndex = 8;
            this.checkCLAVE.UseVisualStyleBackColor = true;
            this.checkCLAVE.CheckedChanged += new System.EventHandler(this.checkCLAVE_CheckedChanged_1);
            // 
            // LIMPIAR
            // 
            this.LIMPIAR.BackColor = System.Drawing.Color.Gray;
            this.LIMPIAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LIMPIAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LIMPIAR.Location = new System.Drawing.Point(703, 434);
            this.LIMPIAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.LIMPIAR.Name = "LIMPIAR";
            this.LIMPIAR.Size = new System.Drawing.Size(143, 31);
            this.LIMPIAR.TabIndex = 9;
            this.LIMPIAR.Text = "LIMPIAR";
            this.LIMPIAR.UseVisualStyleBackColor = false;
            // 
            // MOST_OCULT
            // 
            this.MOST_OCULT.AutoSize = true;
            this.MOST_OCULT.Location = new System.Drawing.Point(720, 362);
            this.MOST_OCULT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.MOST_OCULT.Name = "MOST_OCULT";
            this.MOST_OCULT.Size = new System.Drawing.Size(172, 16);
            this.MOST_OCULT.TabIndex = 11;
            this.MOST_OCULT.Text = "MOSTRAR CONTRASEÑA";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(585, 249);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(65, 114);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 14;
            this.pictureBox3.TabStop = false;
            // 
            // LOGIN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1025, 542);
            this.Controls.Add(this.MOST_OCULT);
            this.Controls.Add(this.LIMPIAR);
            this.Controls.Add(this.checkCLAVE);
            this.Controls.Add(this.SALIR);
            this.Controls.Add(this.INGRESAR);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textCLAVE);
            this.Controls.Add(this.textUSUARIO);
            this.Controls.Add(this.pictureBox3);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "LOGIN";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.LOGIN_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textUSUARIO;
        private System.Windows.Forms.TextBox textCLAVE;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button INGRESAR;
        private System.Windows.Forms.Button SALIR;
        private System.Windows.Forms.CheckBox checkCLAVE;
        private System.Windows.Forms.Button LIMPIAR;
        private System.Windows.Forms.Label MOST_OCULT;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}

