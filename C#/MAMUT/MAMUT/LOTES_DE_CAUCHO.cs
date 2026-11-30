//JOSE ARMANDO ARAJA GUTIERREZ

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
    public partial class LOTES_DE_CAUCHO : Form
    {
        public LOTES_DE_CAUCHO()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void DBGLotes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void listar_lotes()
        {
            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    if (conexion.State != ConnectionState.Open)
                    {
                        conexion.Open();
                    }

                    string sql = "SELECT * FROM LOTE_DE_CAUCHO";

                    using (SqlDataAdapter adaptador = new SqlDataAdapter(sql, conexion))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);
                        DBGLotes.DataSource = tabla;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }

        private void LOTES_DE_CAUCHO_Load(object sender, EventArgs e)
        {
            listar_lotes();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    if (conexion.State != ConnectionState.Open)
                    {
                        conexion.Open();
                    }
                    string sql = "INSERT INTO LOTE_DE_CAUCHO (IdLote, IdAlmacen, Calidad, PesoKg) VALUES (@IdLote, @IdAlmacen, @Calidad, @PesoKg)";
                    using (SqlCommand cmd = new SqlCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@IdLote", textID_Lote.Text.Trim());
                        cmd.Parameters.AddWithValue("@IdAlmacen", textID_Almacenamiento.Text.Trim());
                        cmd.Parameters.AddWithValue("@Calidad", comboCalidad.Text.Trim());
                        cmd.Parameters.AddWithValue("@PesoKg", textPeso.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Registrado correctamente");
                Listar_lotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message);
            }
        }

        private void Listar_lotes()
        {
            try
            {
                string sql = "SELECT * FROM LOTE_DE_CAUCHO";
                using (SqlConnection con = ConexionBD.Conectar())
                using (SqlDataAdapter adaptador = new SqlDataAdapter(sql, con))
                {
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);
                    DBGLotes.DataSource = tabla;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = ConexionBD.Conectar())
                {
                    if (con.State != ConnectionState.Open)
                    {
                        con.Open();
                    }

                    string sql = "UPDATE LOTE_DE_CAUCHO SET IdAlmacen = @alm, Calidad = @cal, PesoKg = @peso WHERE IdLote = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", textID_Lote.Text.Trim());
                    cmd.Parameters.AddWithValue("@alm", textID_Almacenamiento.Text.Trim());
                    cmd.Parameters.AddWithValue("@cal", comboCalidad.Text.Trim());
                    cmd.Parameters.AddWithValue("@peso", textPeso.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Actualizado");
                }
                Listar_lotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textID_Lote.Clear();
            textID_Almacenamiento.Clear();
            comboCalidad.SelectedIndex = -1;
            textPeso.Clear();
            textID_Lote.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textID_Lote.Text))
                {
                    MessageBox.Show("Escribe un ID_Lote para buscar.");
                    textID_Lote.Focus();
                    return;
                }

                using (SqlConnection con = ConexionBD.Conectar()) // Si usas otro nombre de conexión en tu clase, cámbialo aquí
                {
                    string sql = "SELECT * FROM LOTE_DE_CAUCHO WHERE IdLote = @id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", textID_Lote.Text.Trim());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        textID_Almacenamiento.Text = dt.Rows[0]["IdAlmacen"].ToString();
                        comboCalidad.Text = dt.Rows[0]["Calidad"].ToString();
                        textPeso.Text = dt.Rows[0]["PesoKg"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No se encontró ese lote.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textID_Lote.Text))
                {
                    MessageBox.Show("Escribe o selecciona un ID_Lote para eliminar.");
                    textID_Lote.Focus();
                    return;
                }

                DialogResult confirmacion = MessageBox.Show(
                    "¿Seguro que deseas eliminar este lote?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmacion != DialogResult.Yes)
                {
                    return;
                }

                using (SqlConnection con = ConexionBD.Conectar()) // Usa aquí tu conexión actual
                {
                    string sql = "DELETE FROM LOTE_DE_CAUCHO WHERE UPPER(LTRIM(RTRIM(IdLote))) = UPPER(@id)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", textID_Lote.Text.Trim());

                    con.Open();
                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Lote eliminado correctamente.");
                        textID_Lote.Clear();
                        textID_Almacenamiento.Clear();
                        textPeso.Clear();
                        Listar_lotes();
                        // Aquí llamas a tu método para limpiar y recargar DBGLotes
                    }
                    else
                    {
                        MessageBox.Show("No se encontró ese ID_Lote para eliminar.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void comboCalidad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
