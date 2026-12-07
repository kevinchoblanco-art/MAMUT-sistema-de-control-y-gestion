using System.Windows.Forms;

namespace MAMUT
{
    partial class PROVEEDORES
    {/// <summary>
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PROVEEDORES));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textnombre = new System.Windows.Forms.TextBox();
            this.textdireccion = new System.Windows.Forms.TextBox();
            this.texttelefono = new System.Windows.Forms.TextBox();
            this.texttipo = new System.Windows.Forms.TextBox();
            this.textId = new System.Windows.Forms.ComboBox();
            this.MODIFICAR = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.CONSULTAR = new System.Windows.Forms.Button();
            this.ELIMINAR = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.LIMPIAR = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Chocolate;
            this.label1.Location = new System.Drawing.Point(48, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(493, 47);
            this.label1.TabIndex = 2;
            this.label1.Text = "GESTION DE PROVEEDORES";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(43, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "NOMBRE ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(275, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "DIRECCION ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(43, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "TELEFONO ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(275, 155);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 17);
            this.label5.TabIndex = 6;
            this.label5.Text = "TIPO DE PROVEEDOR ";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(100, 223);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(61, 17);
            this.label6.TabIndex = 7;
            this.label6.Text = "BUSCAR ";
            // 
            // textnombre
            // 
            this.textnombre.Location = new System.Drawing.Point(56, 124);
            this.textnombre.Name = "textnombre";
            this.textnombre.Size = new System.Drawing.Size(181, 20);
            this.textnombre.TabIndex = 8;
            // 
            // textdireccion
            // 
            this.textdireccion.Location = new System.Drawing.Point(289, 124);
            this.textdireccion.Name = "textdireccion";
            this.textdireccion.Size = new System.Drawing.Size(190, 20);
            this.textdireccion.TabIndex = 9;
            // 
            // texttelefono
            // 
            this.texttelefono.Location = new System.Drawing.Point(56, 175);
            this.texttelefono.Name = "texttelefono";
            this.texttelefono.Size = new System.Drawing.Size(190, 20);
            this.texttelefono.TabIndex = 10;
            // 
            // texttipo
            // 
            this.texttipo.Location = new System.Drawing.Point(289, 175);
            this.texttipo.Name = "texttipo";
            this.texttipo.Size = new System.Drawing.Size(190, 20);
            this.texttipo.TabIndex = 11;
            // 
            // textId
            // 
            this.textId.FormattingEnabled = true;
            this.textId.Location = new System.Drawing.Point(167, 223);
            this.textId.Name = "textId";
            this.textId.Size = new System.Drawing.Size(189, 21);
            this.textId.TabIndex = 12;
            this.textId.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // MODIFICAR
            // 
            this.MODIFICAR.BackColor = System.Drawing.Color.Chocolate;
            this.MODIFICAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MODIFICAR.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MODIFICAR.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.MODIFICAR.ImageIndex = 21;
            this.MODIFICAR.ImageList = this.imageList1;
            this.MODIFICAR.Location = new System.Drawing.Point(528, 279);
            this.MODIFICAR.Name = "MODIFICAR";
            this.MODIFICAR.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.MODIFICAR.Size = new System.Drawing.Size(163, 31);
            this.MODIFICAR.TabIndex = 13;
            this.MODIFICAR.Text = "MODIFICAR";
            this.MODIFICAR.UseVisualStyleBackColor = false;
            this.MODIFICAR.Click += new System.EventHandler(this.MODIFICAR_Click);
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
            this.imageList1.Images.SetKeyName(28, "70536702-delete-vector-pictogram-style-is-flat-graphic-symbol.png");
            // 
            // CONSULTAR
            // 
            this.CONSULTAR.BackColor = System.Drawing.Color.DarkGray;
            this.CONSULTAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CONSULTAR.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CONSULTAR.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.CONSULTAR.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.CONSULTAR.ImageIndex = 22;
            this.CONSULTAR.ImageList = this.imageList1;
            this.CONSULTAR.Location = new System.Drawing.Point(528, 316);
            this.CONSULTAR.Name = "CONSULTAR";
            this.CONSULTAR.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.CONSULTAR.Size = new System.Drawing.Size(161, 31);
            this.CONSULTAR.TabIndex = 15;
            this.CONSULTAR.Text = "CONSULTAR";
            this.CONSULTAR.UseVisualStyleBackColor = false;
            this.CONSULTAR.Click += new System.EventHandler(this.CONSULTAR_Click);
            // 
            // ELIMINAR
            // 
            this.ELIMINAR.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ELIMINAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ELIMINAR.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ELIMINAR.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.ELIMINAR.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ELIMINAR.ImageIndex = 28;
            this.ELIMINAR.ImageList = this.imageList1;
            this.ELIMINAR.Location = new System.Drawing.Point(528, 390);
            this.ELIMINAR.Name = "ELIMINAR";
            this.ELIMINAR.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.ELIMINAR.Size = new System.Drawing.Size(163, 32);
            this.ELIMINAR.TabIndex = 16;
            this.ELIMINAR.Text = "ELIMINAR";
            this.ELIMINAR.UseVisualStyleBackColor = false;
            this.ELIMINAR.Click += new System.EventHandler(this.ELIMINAR_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(43, 270);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(462, 164);
            this.dataGridView1.TabIndex = 17;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // LIMPIAR
            // 
            this.LIMPIAR.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.LIMPIAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LIMPIAR.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LIMPIAR.ForeColor = System.Drawing.SystemColors.Desktop;
            this.LIMPIAR.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LIMPIAR.ImageIndex = 4;
            this.LIMPIAR.ImageList = this.imageList1;
            this.LIMPIAR.Location = new System.Drawing.Point(528, 353);
            this.LIMPIAR.Name = "LIMPIAR";
            this.LIMPIAR.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.LIMPIAR.Size = new System.Drawing.Size(162, 31);
            this.LIMPIAR.TabIndex = 18;
            this.LIMPIAR.Text = "LIMPIAR";
            this.LIMPIAR.UseVisualStyleBackColor = false;
            this.LIMPIAR.Click += new System.EventHandler(this.LIMPIAR_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Gray;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.ImageIndex = 16;
            this.button2.ImageList = this.imageList1;
            this.button2.Location = new System.Drawing.Point(381, 213);
            this.button2.Margin = new System.Windows.Forms.Padding(0);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.button2.Size = new System.Drawing.Size(320, 36);
            this.button2.TabIndex = 27;
            this.button2.Text = "REGISTRAR NUEVO PROVEEDOR";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-5, -3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(719, 471);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 28;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(540, 85);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(130, 125);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 29;
            this.pictureBox2.TabStop = false;
            // 
            // PROVEEDORES
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 451);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.LIMPIAR);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.ELIMINAR);
            this.Controls.Add(this.CONSULTAR);
            this.Controls.Add(this.MODIFICAR);
            this.Controls.Add(this.textId);
            this.Controls.Add(this.texttipo);
            this.Controls.Add(this.texttelefono);
            this.Controls.Add(this.textdireccion);
            this.Controls.Add(this.textnombre);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "PROVEEDORES";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GESTION DE PROVEEDORES";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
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
        private System.Windows.Forms.TextBox textnombre;
        private System.Windows.Forms.TextBox textdireccion;
        private System.Windows.Forms.TextBox texttelefono;
        private System.Windows.Forms.TextBox texttipo;
        private System.Windows.Forms.ComboBox textId;
        private System.Windows.Forms.Button MODIFICAR;
        private System.Windows.Forms.Button CONSULTAR;
        private System.Windows.Forms.Button ELIMINAR;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button LIMPIAR;
        private Button button2;
        private ImageList imageList1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}