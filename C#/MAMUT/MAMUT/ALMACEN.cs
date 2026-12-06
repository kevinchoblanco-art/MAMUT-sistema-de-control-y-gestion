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

        private void ALMACEN_Load(object sender, EventArgs e)
        {
            // Llenamos el ComboBox con los criterios de búsqueda
            CMDCRITERIO.Items.Clear();
            CMDCRITERIO.Items.Add("ID Almacén");
            CMDCRITERIO.Items.Add("Nombre");
            CMDCRITERIO.Items.Add("Ubicación");
            CMDCRITERIO.Items.Add("Descripción");
            CMDCRITERIO.SelectedIndex = 1; // Selecciona "Nombre" por defecto

            ListarAlmacen();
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

        private void BuscarAlmacen()
        {
            // Si el cuadro de búsqueda está vacío, vuelve a mostrar todos los registros
            if (string.IsNullOrWhiteSpace(textCONSULTA_AL.Text))
            {
                ListarAlmacen();
                return;
            }

            string columna = "";

            // Mapeamos la selección del ComboBox a la columna real de la tabla ALMACEN
            switch (CMDCRITERIO.Text)
            {
                case "ID Almacén":
                    columna = "CAST(IdAlmacen AS VARCHAR)";
                    break;
                case "Nombre":
                    columna = "Nombre";
                    break;
                case "Ubicación":
                    columna = "Ubicacion";
                    break;
                case "Descripción":
                    columna = "Descripcion";
                    break;
                default:
                    MessageBox.Show("Seleccione un criterio de búsqueda válido.");
                    return;
            }

            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    conexion.Open();
                    string sql = $"SELECT * FROM ALMACEN WHERE {columna} LIKE @filtro";

                    using (SqlCommand cmd = new SqlCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@filtro", "%" + textCONSULTA_AL.Text.Trim() + "%");

                        using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                        {
                            DataTable tabla = new DataTable();
                            adaptador.Fill(tabla);
                            DBG_ALMACEN.DataSource = tabla;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar almacén: " + ex.Message);
            }
        }

        

        private void DBG_ALMACEN_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textCONSULTA_AL_TextChanged(object sender, EventArgs e)
        {

        }

        private void CMDCRITERIO_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            BuscarAlmacen();
        }
    }
}


