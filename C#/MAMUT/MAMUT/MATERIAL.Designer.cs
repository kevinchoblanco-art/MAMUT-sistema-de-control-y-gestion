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
            this.textCantidadLlantas = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.labelALmacen = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.rEGISTROSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nUEVOPROVEEDORToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nUEVOMATERIALToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iNVENTARIOToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.DGBMATERIAL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGBMATERIAL
            // 
            this.DGBMATERIAL.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGBMATERIAL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGBMATERIAL.Location = new System.Drawing.Point(234, 174);
            this.DGBMATERIAL.Name = "DGBMATERIAL";
            this.DGBMATERIAL.ReadOnly = true;
            this.DGBMATERIAL.RowHeadersWidth = 51;
            this.DGBMATERIAL.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGBMATERIAL.Size = new System.Drawing.Size(887, 274);
            this.DGBMATERIAL.TabIndex = 0;
            this.DGBMATERIAL.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGBMATERIALES_Cell_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Chocolate;
            this.label1.Location = new System.Drawing.Point(342, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(461, 47);
            this.label1.TabIndex = 1;
            this.label1.Text = "GESTION DE MATERIALES";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // GUARDAR
            // 
            this.GUARDAR.BackColor = System.Drawing.Color.Chocolate;
            this.GUARDAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GUARDAR.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GUARDAR.Location = new System.Drawing.Point(305, 454);
            this.GUARDAR.Name = "GUARDAR";
            this.GUARDAR.Size = new System.Drawing.Size(170, 31);
            this.GUARDAR.TabIndex = 2;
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
            this.LIMPIAR.Location = new System.Drawing.Point(936, 454);
            this.LIMPIAR.Name = "LIMPIAR";
            this.LIMPIAR.Size = new System.Drawing.Size(170, 31);
            this.LIMPIAR.TabIndex = 3;
            this.LIMPIAR.Text = "LIMPIAR";
            this.LIMPIAR.UseVisualStyleBackColor = false;
            this.LIMPIAR.Click += new System.EventHandler(this.LIMPIAR_Click);
            // 
            // ELIMINAR
            // 
            this.ELIMINAR.BackColor = System.Drawing.Color.Silver;
            this.ELIMINAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ELIMINAR.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ELIMINAR.Location = new System.Drawing.Point(522, 454);
            this.ELIMINAR.Name = "ELIMINAR";
            this.ELIMINAR.Size = new System.Drawing.Size(170, 31);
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
            this.comboTIPO_MATERIAL.Location = new System.Drawing.Point(39, 308);
            this.comboTIPO_MATERIAL.Name = "comboTIPO_MATERIAL";
            this.comboTIPO_MATERIAL.Size = new System.Drawing.Size(152, 21);
            this.comboTIPO_MATERIAL.TabIndex = 8;
            this.comboTIPO_MATERIAL.SelectedIndexChanged += new System.EventHandler(this.comboTIPO_MATERIAL_SelectedIndexChanged);
            // 
            // textCANTIDADKG
            // 
            this.textCANTIDADKG.Location = new System.Drawing.Point(39, 244);
            this.textCANTIDADKG.Name = "textCANTIDADKG";
            this.textCANTIDADKG.Size = new System.Drawing.Size(152, 20);
            this.textCANTIDADKG.TabIndex = 7;
            // 
            // rbdisponible
            // 
            this.rbdisponible.AutoSize = true;
            this.rbdisponible.BackColor = System.Drawing.Color.Transparent;
            this.rbdisponible.Checked = true;
            this.rbdisponible.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbdisponible.Location = new System.Drawing.Point(51, 365);
            this.rbdisponible.Name = "rbdisponible";
            this.rbdisponible.Size = new System.Drawing.Size(101, 21);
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
            this.rbenprocesso.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbenprocesso.Location = new System.Drawing.Point(54, 392);
            this.rbenprocesso.Name = "rbenprocesso";
            this.rbenprocesso.Size = new System.Drawing.Size(105, 21);
            this.rbenprocesso.TabIndex = 11;
            this.rbenprocesso.Text = "EN PROCESO";
            this.rbenprocesso.UseVisualStyleBackColor = false;
            this.rbenprocesso.CheckedChanged += new System.EventHandler(this.rbenproceso_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(552, 101);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 17);
            this.label2.TabIndex = 12;
            this.label2.Text = " ID PROVEEDOR";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(229, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 17);
            this.label3.TabIndex = 13;
            this.label3.Text = "ID_PERSONAL";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(40, 211);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 17);
            this.label4.TabIndex = 14;
            this.label4.Text = "CANTIDAD (KG)";
            // 
            // TIPO_DE_MATERIAL
            // 
            this.TIPO_DE_MATERIAL.AutoSize = true;
            this.TIPO_DE_MATERIAL.BackColor = System.Drawing.Color.Transparent;
            this.TIPO_DE_MATERIAL.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TIPO_DE_MATERIAL.Location = new System.Drawing.Point(40, 277);
            this.TIPO_DE_MATERIAL.Name = "TIPO_DE_MATERIAL";
            this.TIPO_DE_MATERIAL.Size = new System.Drawing.Size(126, 17);
            this.TIPO_DE_MATERIAL.TabIndex = 15;
            this.TIPO_DE_MATERIAL.Text = "TIPO DE MATERIAL";
            this.TIPO_DE_MATERIAL.Click += new System.EventHandler(this.TIPO_DE_MATERIAL_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(80, 345);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 17);
            this.label5.TabIndex = 16;
            this.label5.Text = "ESTADO";
            // 
            // combobusqueda
            // 
            this.combobusqueda.BackColor = System.Drawing.SystemColors.MenuBar;
            this.combobusqueda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combobusqueda.FormattingEnabled = true;
            this.combobusqueda.Items.AddRange(new object[] {
            "IdMaterial",
            "IdProveedor",
            "IdPersonal",
            "TipoMaterial"});
            this.combobusqueda.Location = new System.Drawing.Point(405, 142);
            this.combobusqueda.Name = "combobusqueda";
            this.combobusqueda.Size = new System.Drawing.Size(219, 21);
            this.combobusqueda.TabIndex = 17;
            this.combobusqueda.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(231, 146);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 17);
            this.label6.TabIndex = 18;
            this.label6.Text = "BUSCAR POR ";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(739, 139);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 23);
            this.button1.TabIndex = 19;
            this.button1.Text = "CONSULTAR";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnCONSULTA_Click);
            // 
            // textbusqueda
            // 
            this.textbusqueda.Location = new System.Drawing.Point(877, 142);
            this.textbusqueda.Name = "textbusqueda";
            this.textbusqueda.Size = new System.Drawing.Size(244, 20);
            this.textbusqueda.TabIndex = 20;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(24, 431);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(167, 17);
            this.label7.TabIndex = 21;
            this.label7.Text = "FECHA DE RECEBIMIENTO";
            // 
            // ACTUALIZAR
            // 
            this.ACTUALIZAR.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ACTUALIZAR.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.ACTUALIZAR.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ACTUALIZAR.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ACTUALIZAR.Location = new System.Drawing.Point(729, 454);
            this.ACTUALIZAR.Name = "ACTUALIZAR";
            this.ACTUALIZAR.Size = new System.Drawing.Size(170, 31);
            this.ACTUALIZAR.TabIndex = 22;
            this.ACTUALIZAR.Text = "ACTUALIZAR";
            this.ACTUALIZAR.UseVisualStyleBackColor = false;
            this.ACTUALIZAR.Click += new System.EventHandler(this.btnactualizar_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(378, 101);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(45, 17);
            this.label8.TabIndex = 23;
            this.label8.Text = "label8";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(80, 461);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(45, 17);
            this.label9.TabIndex = 24;
            this.label9.Text = "label9";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(686, 101);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(52, 17);
            this.label10.TabIndex = 25;
            this.label10.Text = "label10";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1250, 534);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 26;
            this.pictureBox1.TabStop = false;
            // 
            // textCantidadLlantas
            // 
            this.textCantidadLlantas.Location = new System.Drawing.Point(39, 174);
            this.textCantidadLlantas.Name = "textCantidadLlantas";
            this.textCantidadLlantas.Size = new System.Drawing.Size(120, 20);
            this.textCantidadLlantas.TabIndex = 27;
            this.textCantidadLlantas.TextChanged += new System.EventHandler(this.textCantidadLlantas_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(40, 146);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(131, 13);
            this.label11.TabIndex = 28;
            this.label11.Text = "CANTIDAD DE LLANTAS";
            // 
            // labelALmacen
            // 
            this.labelALmacen.AutoSize = true;
            this.labelALmacen.Location = new System.Drawing.Point(1001, 101);
            this.labelALmacen.Name = "labelALmacen";
            this.labelALmacen.Size = new System.Drawing.Size(41, 13);
            this.labelALmacen.TabIndex = 29;
            this.labelALmacen.Text = "label12";
            this.labelALmacen.Click += new System.EventHandler(this.labelALmacen_Click);
            // 
            // label
            // 
            this.label.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonDropDown;
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(896, 101);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(75, 13);
            this.label.TabIndex = 30;
            this.label.Text = "ID_ALMACEN";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rEGISTROSToolStripMenuItem,
            this.iNVENTARIOToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1133, 24);
            this.menuStrip1.TabIndex = 31;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // rEGISTROSToolStripMenuItem
            // 
            this.rEGISTROSToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nUEVOPROVEEDORToolStripMenuItem,
            this.nUEVOMATERIALToolStripMenuItem});
            this.rEGISTROSToolStripMenuItem.Name = "rEGISTROSToolStripMenuItem";
            this.rEGISTROSToolStripMenuItem.Size = new System.Drawing.Size(77, 20);
            this.rEGISTROSToolStripMenuItem.Text = "REGISTROS";
            // 
            // nUEVOPROVEEDORToolStripMenuItem
            // 
            this.nUEVOPROVEEDORToolStripMenuItem.Name = "nUEVOPROVEEDORToolStripMenuItem";
            this.nUEVOPROVEEDORToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.nUEVOPROVEEDORToolStripMenuItem.Text = "NUEVO PROVEEDOR";
            this.nUEVOPROVEEDORToolStripMenuItem.Click += new System.EventHandler(this.nUEVOPROVEEDORToolStripMenuItem_Click);
            // 
            // nUEVOMATERIALToolStripMenuItem
            // 
            this.nUEVOMATERIALToolStripMenuItem.Name = "nUEVOMATERIALToolStripMenuItem";
            this.nUEVOMATERIALToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.nUEVOMATERIALToolStripMenuItem.Text = "NUEVO MATERIAL";
            // 
            // iNVENTARIOToolStripMenuItem
            // 
            this.iNVENTARIOToolStripMenuItem.Name = "iNVENTARIOToolStripMenuItem";
            this.iNVENTARIOToolStripMenuItem.Size = new System.Drawing.Size(85, 20);
            this.iNVENTARIOToolStripMenuItem.Text = "INVENTARIO";
            this.iNVENTARIOToolStripMenuItem.Click += new System.EventHandler(this.iNVENTARIOToolStripMenuItem_Click);
            // 
            // MATERIAL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1133, 497);
            this.Controls.Add(this.label);
            this.Controls.Add(this.labelALmacen);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.textCantidadLlantas);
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
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.pictureBox1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MATERIAL";
            this.Text = "MATERIAL";
            this.Load += new System.EventHandler(this.MATERIAL_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGBMATERIAL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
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
        private System.Windows.Forms.Button button2;

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox textCantidadLlantas;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label labelALmacen;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem rEGISTROSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nUEVOPROVEEDORToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nUEVOMATERIALToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iNVENTARIOToolStripMenuItem;
    }
}