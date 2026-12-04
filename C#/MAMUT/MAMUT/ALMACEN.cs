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
    public partial class ALMACEN : Form
    {
       
        public ALMACEN()
        {
            InitializeComponent();
        }

        private void DBG_ALMACEN_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void ListarAlmacen()
        {
            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    conexion.Open();
                    string sql = "SELECT * FROM ALMACEN";

                    using (SqlDataAdapter adaptador = new SqlDataAdapter(sql, conexion))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);
                        DBG_ALMACEN.DataSource = tabla;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }
        

        private void ALMACEN_Load(object sender, EventArgs e)
        {
            ListarAlmacen();


        }

        private void textCONSULTA_AL_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void CMDCRITERIO_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
