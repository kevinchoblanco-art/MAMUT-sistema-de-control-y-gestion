//KEVIN CHOQUETARQUI BLANCO

using SistemaLogin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MAMUT
{
    public partial class MAIN_MENU : Form
    {
        public MAIN_MENU()
        {
            InitializeComponent();
            ID.Text = contadores.id;
            usuario.Text = contadores.usuario;
            nombre.Text = contadores.nombre;
            apellidoP.Text = contadores.apellido_paterno;
            apellidoM.Text = contadores.apellido_materno;
            cargo.Text = contadores.cargo;
            
            if (contadores.usuario == "admin" || contadores.usuario == "ADMIN")
            {
                contadores.admin_activo = true;
            }
            else
            {
                contadores.admin_activo = false;
            }
            
        }
        private void cERRARSESIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LOGIN login = new LOGIN();
            this.Hide();
            login.ShowDialog();
            this.Close();
        }

        private void sALIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMATERIAL_Click(object sender, EventArgs e)
        {
            REGISTRO_MATERIAL registro_material = new REGISTRO_MATERIAL();
            registro_material.ShowDialog();
        }

        private void btnLOTES_CAUCHO_Click(object sender, EventArgs e)
        {
            REGISTRO_LOTE newlote = new REGISTRO_LOTE();
            newlote.ShowDialog();
        }
    
        private void gESTIONDEREPORTESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GEST_REPORTES gest_reportes = new GEST_REPORTES();
            gest_reportes.ShowDialog();

        }
        private void PROVEEDOR_Click(object sender, EventArgs e)
        {
            REGISTRO_NUEVO_PROVEEDOR newprov = new REGISTRO_NUEVO_PROVEEDOR();
            newprov.ShowDialog();
        }

        private void gESTIONDEMOVIMIENTOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MOVIMIENTOS material = new MOVIMIENTOS();
            material.ShowDialog();
        }

        private void gESTIONDEUSUSARIOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void MAIN_MENU_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void iNICIOToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            REGISTRO_NUEVO_PERSONAL newperson = new REGISTRO_NUEVO_PERSONAL();
            newperson.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            REPORTAR newreport = new REPORTAR();
            newreport.ShowDialog();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void rEPORTESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GEST_REPORTES gest_reportes = new GEST_REPORTES();
            gest_reportes.ShowDialog();
        }

        private void uSUARIOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            USUARIOS usuarios = new USUARIOS();
            usuarios.ShowDialog();
        }

        private void mOVIMIENTOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MOVIMIENTOS material = new MOVIMIENTOS();
            material.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void apellidoM_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void ID_Click(object sender, EventArgs e)
        {

        }

        private void IDuser_Click(object sender, EventArgs e)
        {

        }

        private void cargo_Click(object sender, EventArgs e)
        {

        }

        private void nombre_Click(object sender, EventArgs e)
        {

        }

        private void apellidoP_Click(object sender, EventArgs e)
        {

        }

        private void usuario_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ALMACEN almacen = new ALMACEN();
            almacen.ShowDialog();
        }

        private void pROVEEDORToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PROVEEDORES gest_proveedores = new PROVEEDORES();
            gest_proveedores.ShowDialog();
        }

        private void lOTESDECAUDHOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LOTES_DE_CAUCHO lotes = new LOTES_DE_CAUCHO();
            lotes.ShowDialog();
        }

        private void mATERIALToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MATERIAL material = new MATERIAL();
            material.ShowDialog();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            ALMACEN almacen = new ALMACEN();
            almacen.ShowDialog();
        }

        private void lOTESDECAUDHOToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            LOTES_DE_CAUCHO lotes = new LOTES_DE_CAUCHO(); 
            lotes.ShowDialog();
        }

        private void pROVEEDORToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            PROVEEDORES gestprov = new PROVEEDORES();
            gestprov.ShowDialog();
        }
    }
}
