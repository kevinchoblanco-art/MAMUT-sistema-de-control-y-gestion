namespace MAMUT
{
    partial class REPORTAR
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(REPORTAR));
            this.label1 = new System.Windows.Forms.Label();
            this.reporte1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.TIPO_REPO = new System.Windows.Forms.ComboBox();
            this.NOMBREREPO = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.DETALLREPO = new System.Windows.Forms.TextBox();
            this.COD = new System.Windows.Forms.Label();
            this.IDU = new System.Windows.Forms.Label();
            this.USERREPO = new System.Windows.Forms.Label();
            this.FECHAREPO = new System.Windows.Forms.Label();
            this.GUARDARREPO = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.salir = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Chocolate;
            this.label1.Location = new System.Drawing.Point(90, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(393, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "REPORTAR OBSERVACION";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // reporte1
            // 
            this.reporte1.AutoSize = true;
            this.reporte1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reporte1.Location = new System.Drawing.Point(18, 99);
            this.reporte1.Name = "reporte1";
            this.reporte1.Size = new System.Drawing.Size(140, 17);
            this.reporte1.TabIndex = 1;
            this.reporte1.Text = "CODIGO DE REPORTE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(291, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "ID DE USUARIO";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(18, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 17);
            this.label3.TabIndex = 3;
            this.label3.Text = "USUARIO";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(291, 129);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 17);
            this.label4.TabIndex = 4;
            this.label4.Text = "FECHA";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(18, 167);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 17);
            this.label5.TabIndex = 5;
            this.label5.Text = "TIPO DE REPORTE";
            // 
            // TIPO_REPO
            // 
            this.TIPO_REPO.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TIPO_REPO.FormattingEnabled = true;
            this.TIPO_REPO.Items.AddRange(new object[] {
            "MOSTRAR TODOS LOS REPORTES",
            "REPORTE DE MATERIAL",
            "REPORTE DE LOTE",
            "REPORTE DE PROVEEDOR",
            "REPORTE DE ERROR DE SISTEMA"});
            this.TIPO_REPO.Location = new System.Drawing.Point(184, 167);
            this.TIPO_REPO.Name = "TIPO_REPO";
            this.TIPO_REPO.Size = new System.Drawing.Size(279, 25);
            this.TIPO_REPO.TabIndex = 9;
            // 
            // NOMBREREPO
            // 
            this.NOMBREREPO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NOMBREREPO.Location = new System.Drawing.Point(184, 214);
            this.NOMBREREPO.Name = "NOMBREREPO";
            this.NOMBREREPO.Size = new System.Drawing.Size(279, 20);
            this.NOMBREREPO.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(18, 213);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(144, 17);
            this.label6.TabIndex = 11;
            this.label6.Text = "NOMBRE DE REPORTE";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(19, 254);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(143, 17);
            this.label7.TabIndex = 12;
            this.label7.Text = "DETALLE DE REPORTE";
            // 
            // DETALLREPO
            // 
            this.DETALLREPO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DETALLREPO.Location = new System.Drawing.Point(184, 255);
            this.DETALLREPO.Multiline = true;
            this.DETALLREPO.Name = "DETALLREPO";
            this.DETALLREPO.Size = new System.Drawing.Size(279, 162);
            this.DETALLREPO.TabIndex = 13;
            this.DETALLREPO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // COD
            // 
            this.COD.AutoSize = true;
            this.COD.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.COD.Location = new System.Drawing.Point(191, 100);
            this.COD.Name = "COD";
            this.COD.Size = new System.Drawing.Size(28, 16);
            this.COD.TabIndex = 14;
            this.COD.Text = "001";
            // 
            // IDU
            // 
            this.IDU.AutoSize = true;
            this.IDU.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IDU.Location = new System.Drawing.Point(435, 101);
            this.IDU.Name = "IDU";
            this.IDU.Size = new System.Drawing.Size(28, 16);
            this.IDU.TabIndex = 15;
            this.IDU.Text = "001";
            // 
            // USERREPO
            // 
            this.USERREPO.AutoSize = true;
            this.USERREPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.USERREPO.Location = new System.Drawing.Point(191, 130);
            this.USERREPO.Name = "USERREPO";
            this.USERREPO.Size = new System.Drawing.Size(45, 16);
            this.USERREPO.TabIndex = 16;
            this.USERREPO.Text = "USER";
            // 
            // FECHAREPO
            // 
            this.FECHAREPO.AutoSize = true;
            this.FECHAREPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FECHAREPO.Location = new System.Drawing.Point(392, 130);
            this.FECHAREPO.Name = "FECHAREPO";
            this.FECHAREPO.Size = new System.Drawing.Size(71, 16);
            this.FECHAREPO.TabIndex = 17;
            this.FECHAREPO.Text = "2007-01-12";
            // 
            // GUARDARREPO
            // 
            this.GUARDARREPO.AllowDrop = true;
            this.GUARDARREPO.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.GUARDARREPO.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.GUARDARREPO.FlatAppearance.BorderSize = 2;
            this.GUARDARREPO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GUARDARREPO.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GUARDARREPO.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.GUARDARREPO.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.GUARDARREPO.ImageIndex = 17;
            this.GUARDARREPO.ImageList = this.imageList1;
            this.GUARDARREPO.Location = new System.Drawing.Point(265, 435);
            this.GUARDARREPO.Name = "GUARDARREPO";
            this.GUARDARREPO.Size = new System.Drawing.Size(208, 43);
            this.GUARDARREPO.TabIndex = 18;
            this.GUARDARREPO.Text = "GUARDAR REPORTE";
            this.GUARDARREPO.UseVisualStyleBackColor = true;
            this.GUARDARREPO.Click += new System.EventHandler(this.GUARDARREPO_Click);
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
            // 
            // salir
            // 
            this.salir.BackColor = System.Drawing.Color.Chocolate;
            this.salir.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.salir.FlatAppearance.BorderSize = 2;
            this.salir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.salir.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salir.ForeColor = System.Drawing.Color.SeaShell;
            this.salir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.salir.ImageIndex = 27;
            this.salir.ImageList = this.imageList1;
            this.salir.Location = new System.Drawing.Point(55, 435);
            this.salir.Name = "salir";
            this.salir.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.salir.Size = new System.Drawing.Size(181, 43);
            this.salir.TabIndex = 19;
            this.salir.Text = "SALIR";
            this.salir.UseVisualStyleBackColor = false;
            this.salir.Click += new System.EventHandler(this.salir_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-21, -264);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(526, 791);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(12, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(72, 62);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 21;
            this.pictureBox2.TabStop = false;
            // 
            // REPORTAR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 521);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.salir);
            this.Controls.Add(this.GUARDARREPO);
            this.Controls.Add(this.FECHAREPO);
            this.Controls.Add(this.USERREPO);
            this.Controls.Add(this.IDU);
            this.Controls.Add(this.COD);
            this.Controls.Add(this.DETALLREPO);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.NOMBREREPO);
            this.Controls.Add(this.TIPO_REPO);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.reporte1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "REPORTAR";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "REPORTAR";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label reporte1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox TIPO_REPO;
        private System.Windows.Forms.TextBox NOMBREREPO;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox DETALLREPO;
        private System.Windows.Forms.Label COD;
        private System.Windows.Forms.Label IDU;
        private System.Windows.Forms.Label USERREPO;
        private System.Windows.Forms.Label FECHAREPO;
        private System.Windows.Forms.Button GUARDARREPO;
        private System.Windows.Forms.Button salir;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}