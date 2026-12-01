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
            this.AGREGAR = new System.Windows.Forms.Button();
            this.CONSULTAR = new System.Windows.Forms.Button();
            this.ELIMINAR = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.LIMPIAR = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Chocolate;
            this.label1.Location = new System.Drawing.Point(68, 42);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(524, 39);
            this.label1.TabIndex = 2;
            this.label1.Text = "GESTION DE PROVEEDORES";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(72, 117);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "NOMBRE ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(72, 154);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(117, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "DIRECCION ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(72, 191);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "TELEFONO ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(72, 230);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(151, 20);
            this.label5.TabIndex = 6;
            this.label5.Text = "TIPO DE PROV. ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(72, 267);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 20);
            this.label6.TabIndex = 7;
            this.label6.Text = "BUSCAR ";
            // 
            // textnombre
            // 
            this.textnombre.Location = new System.Drawing.Point(224, 116);
            this.textnombre.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textnombre.Name = "textnombre";
            this.textnombre.Size = new System.Drawing.Size(252, 22);
            this.textnombre.TabIndex = 8;
            // 
            // textdireccion
            // 
            this.textdireccion.Location = new System.Drawing.Point(224, 153);
            this.textdireccion.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textdireccion.Name = "textdireccion";
            this.textdireccion.Size = new System.Drawing.Size(252, 22);
            this.textdireccion.TabIndex = 9;
            // 
            // texttelefono
            // 
            this.texttelefono.Location = new System.Drawing.Point(224, 190);
            this.texttelefono.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.texttelefono.Name = "texttelefono";
            this.texttelefono.Size = new System.Drawing.Size(252, 22);
            this.texttelefono.TabIndex = 10;
            // 
            // texttipo
            // 
            this.texttipo.Location = new System.Drawing.Point(224, 225);
            this.texttipo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.texttipo.Name = "texttipo";
            this.texttipo.Size = new System.Drawing.Size(252, 22);
            this.texttipo.TabIndex = 11;
            // 
            // textId
            // 
            this.textId.FormattingEnabled = true;
            this.textId.Location = new System.Drawing.Point(224, 261);
            this.textId.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textId.Name = "textId";
            this.textId.Size = new System.Drawing.Size(251, 24);
            this.textId.TabIndex = 12;
            this.textId.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // MODIFICAR
            // 
            this.MODIFICAR.BackColor = System.Drawing.Color.Chocolate;
            this.MODIFICAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MODIFICAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MODIFICAR.Location = new System.Drawing.Point(32, 330);
            this.MODIFICAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MODIFICAR.Name = "MODIFICAR";
            this.MODIFICAR.Size = new System.Drawing.Size(120, 39);
            this.MODIFICAR.TabIndex = 13;
            this.MODIFICAR.Text = "MODIFICAR";
            this.MODIFICAR.UseVisualStyleBackColor = false;
            this.MODIFICAR.Click += new System.EventHandler(this.MODIFICAR_Click);
            // 
            // AGREGAR
            // 
            this.AGREGAR.BackColor = System.Drawing.Color.Silver;
            this.AGREGAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AGREGAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AGREGAR.Location = new System.Drawing.Point(160, 331);
            this.AGREGAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AGREGAR.Name = "AGREGAR";
            this.AGREGAR.Size = new System.Drawing.Size(120, 38);
            this.AGREGAR.TabIndex = 14;
            this.AGREGAR.Text = "AGREGAR";
            this.AGREGAR.UseVisualStyleBackColor = false;
            this.AGREGAR.Click += new System.EventHandler(this.AGREGAR_Click);
            // 
            // CONSULTAR
            // 
            this.CONSULTAR.BackColor = System.Drawing.Color.DarkGray;
            this.CONSULTAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CONSULTAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CONSULTAR.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.CONSULTAR.Location = new System.Drawing.Point(288, 332);
            this.CONSULTAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CONSULTAR.Name = "CONSULTAR";
            this.CONSULTAR.Size = new System.Drawing.Size(135, 38);
            this.CONSULTAR.TabIndex = 15;
            this.CONSULTAR.Text = "CONSULTAR";
            this.CONSULTAR.UseVisualStyleBackColor = false;
            this.CONSULTAR.Click += new System.EventHandler(this.CONSULTAR_Click);
            // 
            // ELIMINAR
            // 
            this.ELIMINAR.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ELIMINAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ELIMINAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ELIMINAR.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.ELIMINAR.Location = new System.Drawing.Point(559, 331);
            this.ELIMINAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ELIMINAR.Name = "ELIMINAR";
            this.ELIMINAR.Size = new System.Drawing.Size(120, 38);
            this.ELIMINAR.TabIndex = 16;
            this.ELIMINAR.Text = "ELIMINAR";
            this.ELIMINAR.UseVisualStyleBackColor = false;
            this.ELIMINAR.Click += new System.EventHandler(this.ELIMINAR_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(32, 388);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(964, 174);
            this.dataGridView1.TabIndex = 17;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // LIMPIAR
            // 
            this.LIMPIAR.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.LIMPIAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LIMPIAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LIMPIAR.ForeColor = System.Drawing.SystemColors.Desktop;
            this.LIMPIAR.Location = new System.Drawing.Point(431, 331);
            this.LIMPIAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.LIMPIAR.Name = "LIMPIAR";
            this.LIMPIAR.Size = new System.Drawing.Size(120, 39);
            this.LIMPIAR.TabIndex = 18;
            this.LIMPIAR.Text = "LIMPIAR";
            this.LIMPIAR.UseVisualStyleBackColor = false;
            this.LIMPIAR.Click += new System.EventHandler(this.LIMPIAR_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(3, -2);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1012, 604);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // PROVEEDORES
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1009, 603);
            this.Controls.Add(this.LIMPIAR);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.ELIMINAR);
            this.Controls.Add(this.CONSULTAR);
            this.Controls.Add(this.AGREGAR);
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
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "PROVEEDORES";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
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
        private System.Windows.Forms.Button AGREGAR;
        private System.Windows.Forms.Button CONSULTAR;
        private System.Windows.Forms.Button ELIMINAR;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button LIMPIAR;
        private PictureBox pictureBox1;
    }
}