//DEYVID JHON ALARCON LINARES 

using SistemaLogin;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MAMUT
{
    public partial class MOVIMIENTOS : Form
    {
        public MOVIMIENTOS()
        {
            InitializeComponent();
            txtFecha_Movimiento.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            llenarTipoMovimiento();
            CargarMovimientos();
        }

        private void CargarMovimientos()
        {
            try
            {
                using (SqlConnection con = ConexionBD.Conectar())
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM MOVIMIENTO", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dtgMovimientos.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dtgMovimientos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un movimiento de la tabla primero.");
                return;
            }

            string id = dtgMovimientos.CurrentRow.Cells[0].Value?.ToString();
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("El registro seleccionado no tiene un ID válido.");
                return;
            }

            if (!decimal.TryParse(txtCantidad_Movimiento.Text, out decimal cantidad))
            {
                MessageBox.Show("Ingresa una cantidad numérica válida.");
                return;
            }

            if (!DateTime.TryParse(txtFecha_Movimiento.Text, out DateTime fecha))
            {
                MessageBox.Show("Ingresa una fecha válida (ej. 2026-12-04 15:30:00).");
                return;
            }

            try
            {
                using (SqlConnection con = ConexionBD.Conectar())
                {
                    con.Open();

                    string query = @"UPDATE MOVIMIENTO
                                     SET CantidadMovida = @CantidadMovida,
                                         FechaMovimiento = @FechaMovimiento,
                                         TipoMovimiento = @TipoMovimiento
                                     WHERE IdMovimiento = @IdMovimiento";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdMovimiento", id);
                        cmd.Parameters.AddWithValue("@CantidadMovida", cantidad);
                        cmd.Parameters.AddWithValue("@FechaMovimiento", fecha);
                        cmd.Parameters.AddWithValue("@TipoMovimiento", cbx_Movimiento.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Movimiento actualizado correctamente.");
                Limpiar();
                CargarMovimientos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dtgMovimientos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un movimiento de la tabla para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = dtgMovimientos.CurrentRow.Cells[0].Value?.ToString();
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("El registro seleccionado no tiene un ID válido.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                $"¿Seguro que deseas eliminar el movimiento {id}?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = ConexionBD.Conectar())
                {
                    con.Open();

                    string query = "DELETE FROM MOVIMIENTO WHERE IdMovimiento = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.VarChar, 50).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Movimiento eliminado.");
                Limpiar();
                CargarMovimientos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => Limpiar();

        private void Limpiar()
        {
            txtCantidad_Movimiento.Clear();
            txtFecha_Movimiento.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            cbx_Movimiento.SelectedIndex = -1;
        }

        private void dtgMovimientos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var f = dtgMovimientos.Rows[e.RowIndex];
            txtCantidad_Movimiento.Text = f.Cells[3].Value?.ToString();
            if (DateTime.TryParse(f.Cells[4].Value?.ToString(), out DateTime fecha))
                txtFecha_Movimiento.Text = fecha.ToString("yyyy-MM-dd HH:mm:ss");
            cbx_Movimiento.Text = f.Cells[5].Value?.ToString();
        }

        private void llenarTipoMovimiento()
        {
            cbx_Movimiento.Items.Clear();
            cbx_Movimiento.DropDownStyle = ComboBoxStyle.DropDownList;

            cbx_Movimiento.Items.Add("Ingreso");
            cbx_Movimiento.Items.Add("Traslado");
            cbx_Movimiento.Items.Add("Salida");
        }

        private void cbx_Movimiento_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = ConexionBD.Conectar())
                {
                    con.Open();
                    string query = "SELECT * FROM MOVIMIENTO WHERE 1=1";
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;

                    if (decimal.TryParse(txtCantidad_Movimiento.Text, out decimal cantidad))
                    {
                        query += " AND CantidadMovida = @Cantidad";
                        cmd.Parameters.AddWithValue("@Cantidad", cantidad);
                    }

                    if (DateTime.TryParse(txtFecha_Movimiento.Text, out DateTime fecha))
                    {
                        query += " AND CAST(FechaMovimiento AS DATE) = @Fecha";
                        cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                    }

                    if (!string.IsNullOrWhiteSpace(cbx_Movimiento.Text))
                    {
                        query += " AND TipoMovimiento = @Tipo";
                        cmd.Parameters.AddWithValue("@Tipo", cbx_Movimiento.Text);
                    }

                    cmd.CommandText = query;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dtgMovimientos.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}