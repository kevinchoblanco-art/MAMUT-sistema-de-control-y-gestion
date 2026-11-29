namespace MAMUT
{
    partial class LOTES_DE_CAUCHO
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
            this.textID_Almacenamiento = new System.Windows.Forms.TextBox();
            this.textID_Lote = new System.Windows.Forms.TextBox();
            this.textPeso = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboCalidad = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.DBGLotes = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DBGLotes)).BeginInit();
            this.SuspendLayout();
            // 
            // textID_Almacenamiento
            // 
            this.textID_Almacenamiento.Location = new System.Drawing.Point(221, 136);
            this.textID_Almacenamiento.Name = "textID_Almacenamiento";
            this.textID_Almacenamiento.Size = new System.Drawing.Size(100, 22);
            this.textID_Almacenamiento.TabIndex = 0;
            // 
            // textID_Lote
            // 
            this.textID_Lote.Location = new System.Drawing.Point(221, 84);
            this.textID_Lote.Name = "textID_Lote";
            this.textID_Lote.Size = new System.Drawing.Size(100, 22);
            this.textID_Lote.TabIndex = 1;
            // 
            // textPeso
            // 
            this.textPeso.Location = new System.Drawing.Point(221, 235);
            this.textPeso.Name = "textPeso";
            this.textPeso.Size = new System.Drawing.Size(100, 22);
            this.textPeso.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.Location = new System.Drawing.Point(63, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "ID_Lote:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(44, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(164, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "ID_Almacenamiento:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label3.Location = new System.Drawing.Point(66, 189);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Calidad:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label4.Location = new System.Drawing.Point(66, 237);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Peso:";
            // 
            // comboCalidad
            // 
            this.comboCalidad.FormattingEnabled = true;
            this.comboCalidad.Items.AddRange(new object[] {
            "Alta",
            "Media",
            "Baja"});
            this.comboCalidad.Location = new System.Drawing.Point(221, 185);
            this.comboCalidad.Name = "comboCalidad";
            this.comboCalidad.Size = new System.Drawing.Size(121, 24);
            this.comboCalidad.TabIndex = 8;
            this.comboCalidad.SelectedIndexChanged += new System.EventHandler(this.comboCalidad_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(100, 494);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(95, 38);
            this.button1.TabIndex = 9;
            this.button1.Text = "Registrar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(316, 494);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(87, 38);
            this.button2.TabIndex = 10;
            this.button2.Text = "Editar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(526, 494);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(98, 38);
            this.button3.TabIndex = 11;
            this.button3.Text = "Eliminar";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(731, 494);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(95, 38);
            this.button4.TabIndex = 12;
            this.button4.Text = "Buscar";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(969, 494);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(98, 38);
            this.button5.TabIndex = 13;
            this.button5.Text = "Limpiar";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // DBGLotes
            // 
            this.DBGLotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DBGLotes.Location = new System.Drawing.Point(48, 307);
            this.DBGLotes.Name = "DBGLotes";
            this.DBGLotes.RowHeadersWidth = 51;
            this.DBGLotes.RowTemplate.Height = 24;
            this.DBGLotes.Size = new System.Drawing.Size(1133, 140);
            this.DBGLotes.TabIndex = 14;
            this.DBGLotes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DBGLotes_CellContentClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label5.Location = new System.Drawing.Point(396, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(204, 29);
            this.label5.TabIndex = 15;
            this.label5.Text = "Lotes de Caucho";
            // 
            // LOTES_DE_CAUCHO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1253, 707);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.DBGLotes);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.comboCalidad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textPeso);
            this.Controls.Add(this.textID_Lote);
            this.Controls.Add(this.textID_Almacenamiento);
            this.Name = "LOTES_DE_CAUCHO";
            this.Text = "LOTES_DE_CAUCHO";
            this.Load += new System.EventHandler(this.LOTES_DE_CAUCHO_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DBGLotes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textID_Almacenamiento;
        private System.Windows.Forms.TextBox textID_Lote;
        private System.Windows.Forms.TextBox textPeso;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboCalidad;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.DataGridView DBGLotes;
        private System.Windows.Forms.Label label5;
    }
}