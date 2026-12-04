namespace MAMUT
{
    partial class ALMACEN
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
            this.label1 = new System.Windows.Forms.Label();
            this.DBG_ALMACEN = new System.Windows.Forms.DataGridView();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.CMDCRITERIO = new System.Windows.Forms.ComboBox();
            this.textCONSULTA_AL = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DBG_ALMACEN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(250, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "INVENTARIO ALMACEN";
            // 
            // DBG_ALMACEN
            // 
            this.DBG_ALMACEN.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DBG_ALMACEN.Location = new System.Drawing.Point(12, 201);
            this.DBG_ALMACEN.Name = "DBG_ALMACEN";
            this.DBG_ALMACEN.Size = new System.Drawing.Size(624, 237);
            this.DBG_ALMACEN.TabIndex = 1;
            this.DBG_ALMACEN.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DBG_ALMACEN_CellContentClick);
            // 
            // CMDCRITERIO
            // 
            this.CMDCRITERIO.FormattingEnabled = true;
            this.CMDCRITERIO.Items.AddRange(new object[] {
            "Nombre",
            "Ubicacion",
            "Descripcion"});
            this.CMDCRITERIO.Location = new System.Drawing.Point(109, 173);
            this.CMDCRITERIO.Name = "CMDCRITERIO";
            this.CMDCRITERIO.Size = new System.Drawing.Size(189, 21);
            this.CMDCRITERIO.TabIndex = 2;
            this.CMDCRITERIO.SelectedIndexChanged += new System.EventHandler(this.CMDCRITERIO_SelectedIndexChanged);
            // 
            // textCONSULTA_AL
            // 
            this.textCONSULTA_AL.Location = new System.Drawing.Point(427, 173);
            this.textCONSULTA_AL.Name = "textCONSULTA_AL";
            this.textCONSULTA_AL.Size = new System.Drawing.Size(209, 20);
            this.textCONSULTA_AL.TabIndex = 3;
            this.textCONSULTA_AL.TextChanged += new System.EventHandler(this.textCONSULTA_AL_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 176);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "BUSCAR POR: ";
            // 
            // ALMACEN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(648, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textCONSULTA_AL);
            this.Controls.Add(this.CMDCRITERIO);
            this.Controls.Add(this.DBG_ALMACEN);
            this.Controls.Add(this.label1);
            this.Name = "ALMACEN";
            this.Text = "ALMACEN";
            this.Load += new System.EventHandler(this.ALMACEN_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DBG_ALMACEN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DBG_ALMACEN;
        private System.Windows.Forms.ComboBox CMDCRITERIO;
        private System.Windows.Forms.TextBox textCONSULTA_AL;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.BindingSource bindingSource1;
    }
}