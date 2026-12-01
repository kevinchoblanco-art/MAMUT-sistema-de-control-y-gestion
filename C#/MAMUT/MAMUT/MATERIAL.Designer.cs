namespace MAMUT
{
    partial class MATERIAL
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MATERIAL));
            this.DGBMATERIAL = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.GUARDAR = new System.Windows.Forms.Button();
            this.LIMPIAR = new System.Windows.Forms.Button();
            this.ELIMINAR = new System.Windows.Forms.Button();
            this.comboTIPO_MATERIAL = new System.Windows.Forms.ComboBox();
            this.textCANTIDADKG = new System.Windows.Forms.TextBox();
            this.rbdisponible = new System.Windows.Forms.RadioButton();
            this.rbenprocesso = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TIPO_DE_MATERIAL = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.combobusqueda = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.textbusqueda = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.ACTUALIZAR = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.DGBMATERIAL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // DGBMATERIAL
            // 
            this.DGBMATERIAL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGBMATERIAL.Location = new System.Drawing.Point(305, 208);
            this.DGBMATERIAL.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DGBMATERIAL.Name = "DGBMATERIAL";
            this.DGBMATERIAL.RowHeadersWidth = 51;
            this.DGBMATERIAL.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGBMATERIAL.Size = new System.Drawing.Size(804, 391);
            this.DGBMATERIAL.TabIndex = 0;
            this.DGBMATERIAL.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGBMATERIALES_Cell_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Chocolate;
            this.label1.Location = new System.Drawing.Point(346, 46);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(476, 39);
            this.label1.TabIndex = 1;
            this.label1.Text = "GESTION DE MATERIALES";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // GUARDAR
            // 
            this.GUARDAR.BackColor = System.Drawing.Color.Chocolate;
            this.GUARDAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GUARDAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GUARDAR.Location = new System.Drawing.Point(16, 433);
            this.GUARDAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.GUARDAR.Name = "GUARDAR";
            this.GUARDAR.Size = new System.Drawing.Size(265, 28);
            this.GUARDAR.TabIndex = 2;
            this.GUARDAR.Text = "GUARDAR";
            this.GUARDAR.UseVisualStyleBackColor = false;
            this.GUARDAR.Click += new System.EventHandler(this.GUARDAR_Click);
            // 
            // LIMPIAR
            // 
            this.LIMPIAR.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LIMPIAR.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.LIMPIAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LIMPIAR.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.LIMPIAR.Location = new System.Drawing.Point(16, 546);
            this.LIMPIAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.LIMPIAR.Name = "LIMPIAR";
            this.LIMPIAR.Size = new System.Drawing.Size(265, 28);
            this.LIMPIAR.TabIndex = 3;
            this.LIMPIAR.Text = "LIMPIAR";
            this.LIMPIAR.UseVisualStyleBackColor = false;
            this.LIMPIAR.Click += new System.EventHandler(this.LIMPIAR_Click);
            // 
            // ELIMINAR
            // 
            this.ELIMINAR.BackColor = System.Drawing.Color.Silver;
            this.ELIMINAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ELIMINAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ELIMINAR.Location = new System.Drawing.Point(16, 469);
            this.ELIMINAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ELIMINAR.Name = "ELIMINAR";
            this.ELIMINAR.Size = new System.Drawing.Size(265, 28);
            this.ELIMINAR.TabIndex = 4;
            this.ELIMINAR.Text = "ELIMINAR";
            this.ELIMINAR.UseVisualStyleBackColor = false;
            this.ELIMINAR.Click += new System.EventHandler(this.ELIMINAR_Click);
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
            this.comboTIPO_MATERIAL.Location = new System.Drawing.Point(40, 223);
            this.comboTIPO_MATERIAL.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboTIPO_MATERIAL.Name = "comboTIPO_MATERIAL";
            this.comboTIPO_MATERIAL.Size = new System.Drawing.Size(201, 24);
            this.comboTIPO_MATERIAL.TabIndex = 8;
            this.comboTIPO_MATERIAL.SelectedIndexChanged += new System.EventHandler(this.comboTIPO_MATERIAL_SelectedIndexChanged);
            // 
            // textCANTIDADKG
            // 
            this.textCANTIDADKG.Location = new System.Drawing.Point(40, 175);
            this.textCANTIDADKG.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textCANTIDADKG.Name = "textCANTIDADKG";
            this.textCANTIDADKG.Size = new System.Drawing.Size(201, 22);
            this.textCANTIDADKG.TabIndex = 7;
            // 
            // rbdisponible
            // 
            this.rbdisponible.AutoSize = true;
            this.rbdisponible.BackColor = System.Drawing.Color.Transparent;
            this.rbdisponible.Checked = true;
            this.rbdisponible.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbdisponible.Location = new System.Drawing.Point(67, 296);
            this.rbdisponible.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbdisponible.Name = "rbdisponible";
            this.rbdisponible.Size = new System.Drawing.Size(141, 24);
            this.rbdisponible.TabIndex = 10;
            this.rbdisponible.TabStop = true;
            this.rbdisponible.Text = "DISPONIBLE";
            this.rbdisponible.UseVisualStyleBackColor = false;
            this.rbdisponible.CheckedChanged += new System.EventHandler(this.rbdisponible_CheckedChanged);
            // 
            // rbenprocesso
            // 
            this.rbenprocesso.AutoSize = true;
            this.rbenprocesso.BackColor = System.Drawing.Color.Transparent;
            this.rbenprocesso.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbenprocesso.Location = new System.Drawing.Point(67, 324);
            this.rbenprocesso.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbenprocesso.Name = "rbenprocesso";
            this.rbenprocesso.Size = new System.Drawing.Size(151, 24);
            this.rbenprocesso.TabIndex = 11;
            this.rbenprocesso.Text = "EN PROCESO";
            this.rbenprocesso.UseVisualStyleBackColor = false;
            this.rbenprocesso.CheckedChanged += new System.EventHandler(this.rbenproceso_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(36, 118);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 20);
            this.label2.TabIndex = 12;
            this.label2.Text = " ID PROVEEDOR";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(290, 119);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 20);
            this.label3.TabIndex = 13;
            this.label3.Text = "ID_PERSONAL";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(36, 151);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(149, 20);
            this.label4.TabIndex = 14;
            this.label4.Text = "CANTIDAD (KG)";
            // 
            // TIPO_DE_MATERIAL
            // 
            this.TIPO_DE_MATERIAL.AutoSize = true;
            this.TIPO_DE_MATERIAL.BackColor = System.Drawing.Color.Transparent;
            this.TIPO_DE_MATERIAL.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TIPO_DE_MATERIAL.Location = new System.Drawing.Point(36, 199);
            this.TIPO_DE_MATERIAL.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.TIPO_DE_MATERIAL.Name = "TIPO_DE_MATERIAL";
            this.TIPO_DE_MATERIAL.Size = new System.Drawing.Size(180, 20);
            this.TIPO_DE_MATERIAL.TabIndex = 15;
            this.TIPO_DE_MATERIAL.Text = "TIPO DE MATERIAL";
            this.TIPO_DE_MATERIAL.Click += new System.EventHandler(this.TIPO_DE_MATERIAL_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(101, 262);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 20);
            this.label5.TabIndex = 16;
            this.label5.Text = "ESTADO";
            // 
            // combobusqueda
            // 
            this.combobusqueda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combobusqueda.FormattingEnabled = true;
            this.combobusqueda.Items.AddRange(new object[] {
            "IdMaterial",
            "IdProveedor",
            "IdPersonal",
            "TipoMaterial"});
            this.combobusqueda.Location = new System.Drawing.Point(435, 163);
            this.combobusqueda.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.combobusqueda.Name = "combobusqueda";
            this.combobusqueda.Size = new System.Drawing.Size(160, 24);
            this.combobusqueda.TabIndex = 17;
            this.combobusqueda.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(291, 167);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 20);
            this.label6.TabIndex = 18;
            this.label6.Text = "BUSCAR POR ";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(640, 159);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(137, 28);
            this.button1.TabIndex = 19;
            this.button1.Text = "CONSULTAR";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnCONSULTA_Click);
            // 
            // textbusqueda
            // 
            this.textbusqueda.Location = new System.Drawing.Point(785, 163);
            this.textbusqueda.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textbusqueda.Name = "textbusqueda";
            this.textbusqueda.Size = new System.Drawing.Size(324, 22);
            this.textbusqueda.TabIndex = 20;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 367);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(280, 16);
            this.label7.TabIndex = 21;
            this.label7.Text = "INSERTAR FECHA DE RECEBIMIENTO";
            // 
            // ACTUALIZAR
            // 
            this.ACTUALIZAR.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ACTUALIZAR.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.ACTUALIZAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ACTUALIZAR.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ACTUALIZAR.Location = new System.Drawing.Point(16, 505);
            this.ACTUALIZAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ACTUALIZAR.Name = "ACTUALIZAR";
            this.ACTUALIZAR.Size = new System.Drawing.Size(265, 33);
            this.ACTUALIZAR.TabIndex = 22;
            this.ACTUALIZAR.Text = "ACTUALIZAR";
            this.ACTUALIZAR.UseVisualStyleBackColor = false;
            this.ACTUALIZAR.Click += new System.EventHandler(this.btnactualizar_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(432, 121);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 16);
            this.label8.TabIndex = 23;
            this.label8.Text = "label8";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(120, 395);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(44, 16);
            this.label9.TabIndex = 24;
            this.label9.Text = "label9";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(200, 122);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(51, 16);
            this.label10.TabIndex = 25;
            this.label10.Text = "label10";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1, -2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1147, 610);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 26;
            this.pictureBox1.TabStop = false;
            // 
            // MATERIAL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 612);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.ACTUALIZAR);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textbusqueda);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.combobusqueda);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.TIPO_DE_MATERIAL);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rbenprocesso);
            this.Controls.Add(this.rbdisponible);
            this.Controls.Add(this.comboTIPO_MATERIAL);
            this.Controls.Add(this.textCANTIDADKG);
            this.Controls.Add(this.ELIMINAR);
            this.Controls.Add(this.LIMPIAR);
            this.Controls.Add(this.GUARDAR);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DGBMATERIAL);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MATERIAL";
            this.Text = "MATERIAL";
            this.Load += new System.EventHandler(this.MATERIAL_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGBMATERIAL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DGBMATERIAL;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button GUARDAR;
        private System.Windows.Forms.Button LIMPIAR;
        private System.Windows.Forms.Button ELIMINAR;
        private System.Windows.Forms.ComboBox comboTIPO_MATERIAL;
        private System.Windows.Forms.TextBox textCANTIDADKG;
        private System.Windows.Forms.RadioButton rbdisponible;
        private System.Windows.Forms.RadioButton rbenprocesso;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label TIPO_DE_MATERIAL;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox combobusqueda;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textbusqueda;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button ACTUALIZAR;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}