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
    public partial class REGISTRO_MATERIAL : Form
    {
        public REGISTRO_MATERIAL()
        {
            InitializeComponent();
        }

        private void REGISTRO_MATERIAL_Load(object sender, EventArgs e)
        {
            label2.Text = ObtenerProximoIdMaterial();
        }

        private string ObtenerProximoIdMaterial()
        {
            // IDENT_CURRENT devuelve el último ID real generado por SQL Server (aunque se hayan borrado filas)
            string consulta = "SELECT ISNULL(IDENT_CURRENT('MATERIAL'), 0) + 1";

            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        object resultado = comando.ExecuteScalar();
                        return resultado != null ? resultado.ToString() : "1";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el próximo IdMaterial: " + ex.Message);
                return "Error";
            }
        }

        private void GUARDAR_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    contadores.idAlmacen = 1; 
                    conexion.Open();

                    string sql = "SET NOCOUNT ON; " +
                        "INSERT INTO MATERIAL (IdPersonal, IdAlmacen, TipoMaterial, Estado, CantidadLlantas, CantidadKg, FechaRecep) " +
                        "VALUES (@idPers, @idAlm, @tipo, @estado, @cantLlantas, @cantKg, @fecha); " +
                        "SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idPers", int.Parse(contadores.id));
                        cmd.Parameters.AddWithValue("@idAlm", contadores.idAlmacen);
                        cmd.Parameters.AddWithValue("@tipo", comboTIPO_MATERIAL.Text);
                        cmd.Parameters.AddWithValue("@estado", rbdisponible.Checked ? "Disponible" : "En proceso");
                        cmd.Parameters.AddWithValue("@cantLlantas", int.Parse(textCantidadLlantas.Text));
                        cmd.Parameters.AddWithValue("@cantKg", decimal.Parse(textCANTIDADKG.Text));
                        cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(contadores.fecha));

                        int idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                        MessageBox.Show("Material guardado con éxito. ID generado: " + idGenerado);
                    }
                }

                LIMPIAR_Click(sender, e);
                label2.Text = ObtenerProximoIdMaterial(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void LIMPIAR_Click(object sender, EventArgs e)
        {
            textCANTIDADKG.Clear();
            comboTIPO_MATERIAL.SelectedIndex = -1;
            rbdisponible.Checked = false;
            rbenprocesso.Checked = false;
            textCantidadLlantas.Clear();
        }


        


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }   
}
