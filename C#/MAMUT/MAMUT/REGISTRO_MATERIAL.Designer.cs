using System;

namespace MAMUT
{
    partial class REGISTRO_MATERIAL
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(REGISTRO_MATERIAL));
            this.textCantidadLlantas = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.rbenprocesso = new System.Windows.Forms.RadioButton();
            this.rbdisponible = new System.Windows.Forms.RadioButton();
            this.comboTIPO_MATERIAL = new System.Windows.Forms.ComboBox();
            this.textCANTIDADKG = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.TIPO_DE_MATERIAL = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.GUARDAR = new System.Windows.Forms.Button();
            this.LIMPIAR = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // textCantidadLlantas
            // 
            this.textCantidadLlantas.Location = new System.Drawing.Point(102, 204);
            this.textCantidadLlantas.Name = "textCantidadLlantas";
            this.textCantidadLlantas.Size = new System.Drawing.Size(310, 20);
            this.textCantidadLlantas.TabIndex = 33;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(275, 367);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(164, 17);
            this.label7.TabIndex = 32;
            this.label7.Text = "FECHA DE RECIBIMIENTO";
            // 
            // rbenprocesso
            // 
            this.rbenprocesso.AutoSize = true;
            this.rbenprocesso.BackColor = System.Drawing.Color.Transparent;
            this.rbenprocesso.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbenprocesso.Location = new System.Drawing.Point(121, 394);
            this.rbenprocesso.Name = "rbenprocesso";
            this.rbenprocesso.Size = new System.Drawing.Size(105, 21);
            this.rbenprocesso.TabIndex = 31;
            this.rbenprocesso.Text = "EN PROCESO";
            this.rbenprocesso.UseVisualStyleBackColor = false;
            this.rbenprocesso.CheckedChanged += new System.EventHandler(this.rbenprocesso_CheckedChanged);
            // 
            // rbdisponible
            // 
            this.rbdisponible.AutoSize = true;
            this.rbdisponible.BackColor = System.Drawing.Color.Transparent;
            this.rbdisponible.Checked = true;
            this.rbdisponible.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbdisponible.Location = new System.Drawing.Point(125, 367);
            this.rbdisponible.Name = "rbdisponible";
            this.rbdisponible.Size = new System.Drawing.Size(101, 21);
            this.rbdisponible.TabIndex = 30;
            this.rbdisponible.TabStop = true;
            this.rbdisponible.Text = "DISPONIBLE";
            this.rbdisponible.UseVisualStyleBackColor = false;
            // 
            // comboTIPO_MATERIAL
            // 
            this.comboTIPO_MATERIAL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTIPO_MATERIAL.FormattingEnabled = true;
            this.comboTIPO_MATERIAL.Items.AddRange(new object[] {
            "Neumatico usado",
            "Caucho molido",
            "Neumatico pequeño",
            "Neumatico mediano"});
            this.comboTIPO_MATERIAL.Location = new System.Drawing.Point(102, 310);
            this.comboTIPO_MATERIAL.Name = "comboTIPO_MATERIAL";
            this.comboTIPO_MATERIAL.Size = new System.Drawing.Size(310, 21);
            this.comboTIPO_MATERIAL.TabIndex = 29;
            // 
            // textCANTIDADKG
            // 
            this.textCANTIDADKG.Location = new System.Drawing.Point(102, 257);
            this.textCANTIDADKG.Name = "textCANTIDADKG";
            this.textCANTIDADKG.Size = new System.Drawing.Size(310, 20);
            this.textCANTIDADKG.TabIndex = 28;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(99, 184);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(157, 17);
            this.label11.TabIndex = 38;
            this.label11.Text = "CANTIDAD DE LLANTAS";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(336, 394);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(45, 17);
            this.label9.TabIndex = 37;
            this.label9.Text = "label9";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(149, 347);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 17);
            this.label5.TabIndex = 36;
            this.label5.Text = "ESTADO";
            // 
            // TIPO_DE_MATERIAL
            // 
            this.TIPO_DE_MATERIAL.AutoSize = true;
            this.TIPO_DE_MATERIAL.BackColor = System.Drawing.Color.Transparent;
            this.TIPO_DE_MATERIAL.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TIPO_DE_MATERIAL.Location = new System.Drawing.Point(100, 290);
            this.TIPO_DE_MATERIAL.Name = "TIPO_DE_MATERIAL";
            this.TIPO_DE_MATERIAL.Size = new System.Drawing.Size(126, 17);
            this.TIPO_DE_MATERIAL.TabIndex = 35;
            this.TIPO_DE_MATERIAL.Text = "TIPO DE MATERIAL";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(100, 237);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 17);
            this.label4.TabIndex = 34;
            this.label4.Text = "CANTIDAD (KG)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Chocolate;
            this.label1.ImageIndex = 28;
            this.label1.Location = new System.Drawing.Point(144, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(259, 94);
            this.label1.TabIndex = 39;
            this.label1.Text = "REGISTRO DE \r\nMATERIAL";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // GUARDAR
            // 
            this.GUARDAR.BackColor = System.Drawing.Color.Chocolate;
            this.GUARDAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GUARDAR.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GUARDAR.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.GUARDAR.ImageIndex = 25;
            this.GUARDAR.ImageList = this.imageList1;
            this.GUARDAR.Location = new System.Drawing.Point(266, 452);
            this.GUARDAR.Name = "GUARDAR";
            this.GUARDAR.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.GUARDAR.Size = new System.Drawing.Size(170, 41);
            this.GUARDAR.TabIndex = 40;
            this.GUARDAR.Text = "GUARDAR";
            this.GUARDAR.UseVisualStyleBackColor = false;
            this.GUARDAR.Click += new System.EventHandler(this.GUARDAR_Click);
            // 
            // LIMPIAR
            // 
            this.LIMPIAR.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LIMPIAR.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.LIMPIAR.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LIMPIAR.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.LIMPIAR.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LIMPIAR.ImageIndex = 4;
            this.LIMPIAR.ImageList = this.imageList1;
            this.LIMPIAR.Location = new System.Drawing.Point(65, 452);
            this.LIMPIAR.Name = "LIMPIAR";
            this.LIMPIAR.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.LIMPIAR.Size = new System.Drawing.Size(170, 41);
            this.LIMPIAR.TabIndex = 41;
            this.LIMPIAR.Text = "LIMPIAR";
            this.LIMPIAR.UseVisualStyleBackColor = false;
            this.LIMPIAR.Click += new System.EventHandler(this.LIMPIAR_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(166, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 17);
            this.label2.TabIndex = 42;
            this.label2.Text = "label2";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(71, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 17);
            this.label3.TabIndex = 43;
            this.label3.Text = "ID MATERIAL";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(376, 146);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(52, 17);
            this.label10.TabIndex = 45;
            this.label10.Text = "label10";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(263, 146);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 17);
            this.label6.TabIndex = 44;
            this.label6.Text = " ID PROVEEDOR";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-459, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(973, 534);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 46;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(12, 29);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(104, 94);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 47;
            this.pictureBox2.TabStop = false;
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
            this.imageList1.Images.SetKeyName(27, "45807648-logout-sign-icon-sign-out-button.png");
            this.imageList1.Images.SetKeyName(28, "70536702-delete-vector-pictogram-style-is-flat-graphic-symbol (1).png");
            // 
            // REGISTRO_MATERIAL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 521);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LIMPIAR);
            this.Controls.Add(this.GUARDAR);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.TIPO_DE_MATERIAL);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textCantidadLlantas);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.rbenprocesso);
            this.Controls.Add(this.rbdisponible);
            this.Controls.Add(this.comboTIPO_MATERIAL);
            this.Controls.Add(this.textCANTIDADKG);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "REGISTRO_MATERIAL";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "REGISTRO DE MATERIAL";
            this.Load += new System.EventHandler(this.REGISTRO_MATERIAL_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void rbenprocesso_CheckedChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.TextBox textCantidadLlantas;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton rbenprocesso;
        private System.Windows.Forms.RadioButton rbdisponible;
        private System.Windows.Forms.ComboBox comboTIPO_MATERIAL;
        private System.Windows.Forms.TextBox textCANTIDADKG;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label TIPO_DE_MATERIAL;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button GUARDAR;
        private System.Windows.Forms.Button LIMPIAR;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ImageList imageList1;
    }
}