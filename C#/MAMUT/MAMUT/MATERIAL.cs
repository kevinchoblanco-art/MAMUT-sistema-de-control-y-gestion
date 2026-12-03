//GIOVANI VICTOR MAYTA CHURA	

using SistemaLogin;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MAMUT
{
    public partial class MATERIAL : Form
    {
        private int idSeleccionado;
        public MATERIAL()
        {
            InitializeComponent();
        }

        private void ListarMateriales()
        {
            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    conexion.Open();
                    string sql = "SELECT * FROM MATERIAL";

                    using (SqlDataAdapter adaptador = new SqlDataAdapter(sql, conexion))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);
                        DGBMATERIAL.DataSource = tabla;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }
        private void MATERIAL_Load(object sender, EventArgs e)
        {

            ListarMateriales();

            label8.Text = contadores.id;
            label9.Text = contadores.fecha;

            CargarUltimoIdProveedor();
        }

        private void CargarUltimoIdProveedor()
        {
           
            

            string consulta = "SELECT TOP 1 IdProveedor FROM PROVEEDOR ORDER BY IdProveedor DESC";

            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar()) 
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        object resultado = comando.ExecuteScalar();

                        if (resultado != null && resultado != DBNull.Value)
                        {
                            // Cambia "lblIdProveedor" por el nombre real de tu Label
                            label10.Text = resultado.ToString();
                        }
                        else
                        {
                            label10.Text = "Sin registros";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el ID de proveedor: " + ex.Message);
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ELIMINAR_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGBMATERIAL.SelectedRows.Count > 0)
                {
                    int idSeleccionado = Convert.ToInt32(
                        DGBMATERIAL.SelectedRows[0].Cells["IdMaterial"].Value);

                    DialogResult respuesta = MessageBox.Show("DESEA ELIMINAR EL REGISTRO SELECIONADO ?",
                        "CONFIRMAR ELIMINACION", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.No)
                    {
                        return;
                    }



                    using (SqlConnection conexion = ConexionBD.Conectar())
                    {
                        conexion.Open();
                        string sql = "DELETE FROM MATERIAL WHERE IdMaterial = @id";

                        using (SqlCommand cmd = new SqlCommand(sql, conexion))
                        {
                            cmd.Parameters.AddWithValue("@id", idSeleccionado);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Material eliminado con éxito.");
                    ListarMateriales();
                    LIMPIAR_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Selecciona una fila completa de la tabla para eliminar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void LIMPIAR_Click(object sender, EventArgs e)
        {


            textCANTIDADKG.Clear();
            comboTIPO_MATERIAL.SelectedIndex = -1;
            rbdisponible.Checked = false;
            rbenprocesso.Checked = false;

        }

        private void GUARDAR_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    conexion.Open();
                    string sql = "INSERT INTO MATERIAL " +
                        "(IdProveedor, IdPersonal, TipoMaterial, Estado, CantidadKg, FechaRecep)" +
                        " VALUES (@idProv, @idPers, @tipo, @estado, @cant, @fecha)";

                    using (SqlCommand cmd = new SqlCommand(sql, conexion))
                    {

                        cmd.Parameters.AddWithValue("@idPers", int.Parse(contadores.id));
                        cmd.Parameters.AddWithValue("@tipo", comboTIPO_MATERIAL.Text);
                        cmd.Parameters.AddWithValue("@estado", rbdisponible.Checked ? "Disponible" : "En proceso");
                        cmd.Parameters.AddWithValue("@cant", decimal.Parse(textCANTIDADKG.Text));
                        cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(contadores.fecha));

                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Material guardado con éxito.");
                ListarMateriales();
                LIMPIAR_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }
        private void btnCONSULTA_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    conexion.Open();
                    string columna = combobusqueda.Text;
                    string sql = $"SELECT * FROM MATERIAL WHERE {columna} LIKE @valor";

                    using (SqlCommand cmd = new SqlCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@valor", "%" + textbusqueda.Text + "%");
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);
                        DGBMATERIAL.DataSource = tabla;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void rbdisponible_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbenproceso_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void TIPO_DE_MATERIAL_Click(object sender, EventArgs e)
        {

        }
        int selectedRowIndex = -1;



        private void comboTIPO_MATERIAL_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnactualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGBMATERIAL.SelectedRows.Count > 0)
                {
                    int idSeleccionado = Convert.ToInt32(
                        DGBMATERIAL.SelectedRows[0].Cells["IdMaterial"].Value);
                    using (SqlConnection conexion = ConexionBD.Conectar())
                    {
                        conexion.Open();
                        string sql = "UPDATE MATERIAL SET " +
                           
                            "IdPersonal = @idPers, " +
                            "TipoMaterial = @tipo, " +
                            "Estado = @estado, " +
                            "CantidadKg = @cant, " +
                            "FechaRecep = @fecha " +
                            "WHERE IdMaterial = @id";
                        using (SqlCommand cmd = new SqlCommand(sql, conexion))
                        {
                            cmd.Parameters.AddWithValue("@idProv", int.Parse(label10.Text));
                    

                            cmd.Parameters.AddWithValue("@idPers", int.Parse(contadores.id));
                            cmd.Parameters.AddWithValue("@tipo", comboTIPO_MATERIAL.Text);
                            cmd.Parameters.AddWithValue("@estado", rbdisponible.Checked ? "Disponible" : "En proceso");
                            cmd.Parameters.AddWithValue("@cant", decimal.Parse(textCANTIDADKG.Text));
                            cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(contadores.fecha));
                            cmd.Parameters.AddWithValue("@id", idSeleccionado);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Material actualizado con éxito.");
                    ListarMateriales();
                    LIMPIAR_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Selecciona una fila completa de la tabla para actualizar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }



        private void DGBMATERIALES_Cell_Click(object sender, DataGridViewCellEventArgs e)
        {


            if (e.RowIndex >= 0)
            {

                DataGridViewRow columna = DGBMATERIAL.Rows[e.RowIndex];

                label10.Text = columna.Cells["IdProveedor"].Value.ToString();

                comboTIPO_MATERIAL.Text = columna.Cells["TipoMaterial"].Value.ToString();
                textCANTIDADKG.Text = columna.Cells["CantidadKg"].Value.ToString();


                string estado = columna.Cells["Estado"].Value.ToString();
                rbdisponible.Checked = (estado == "Disponible");
                rbenprocesso.Checked = (estado == "En proceso");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            REGISTRO_NUEVO_PROVEEDOR newprov = new REGISTRO_NUEVO_PROVEEDOR();
            newprov.ShowDialog();
        }
    }
}
