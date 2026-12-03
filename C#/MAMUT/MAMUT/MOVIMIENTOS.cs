//DEYVID JHON ALARCON LINARES 

using SistemaLogin;
using System;
using System.Collections.Generic;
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
            CargarMovimientos();
            llenarCargo();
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
            string id = txtId_movimiento.Text;
            if (string.IsNullOrWhiteSpace(id) && dtgMovimientos.CurrentRow != null)
                id = dtgMovimientos.CurrentRow.Cells[0].Value?.ToString();

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Selecciona un movimiento de la tabla primero.");
                return;
            }

            if (!decimal.TryParse(txtCantidad_Movimiento.Text, out decimal cantidad))
            {
                MessageBox.Show("Ingresa una cantidad numérica válida.");
                return;
            }

            try
            {
                using (SqlConnection con = ConexionBD.Conectar())
                {
                    con.Open();

                    string query = @"UPDATE MOVIMIENTO
                         SET IdLote = @IdLote,
                             IdPersonal = @IdPersonal,
                             CantidadMovida = @CantidadMovida,
                             FechaMovimiento = @FechaMovimiento,
                             TipoMovimiento = @TipoMovimiento
                         WHERE IdMovimiento = @IdMovimiento";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IdMovimiento", id);
                        cmd.Parameters.AddWithValue("@IdLote", txtId_Lote.Text.Trim());
                        cmd.Parameters.AddWithValue("@IdPersonal", txtId_Personal.Text.Trim());
                        cmd.Parameters.AddWithValue("@CantidadMovida", cantidad);
                        cmd.Parameters.AddWithValue("@FechaMovimiento", txtFecha_Movimiento.Text.Trim());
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
            if (string.IsNullOrWhiteSpace(txtId_movimiento.Text))
            {
                MessageBox.Show("Selecciona o ingresa un movimiento para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar este movimiento?",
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
                        cmd.Parameters.Add("@id", SqlDbType.VarChar, 50).Value = txtId_movimiento.Text.Trim();
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas == 0)
                        {
                            MessageBox.Show("No se encontró ningún movimiento con ese ID.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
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
            txtId_movimiento.Clear();
            txtId_Lote.Clear();
            txtId_Personal.Clear();
            txtCantidad_Movimiento.Clear();
            txtFecha_Movimiento.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            cbx_Movimiento.SelectedIndex = -1;
        }

        private void dtgMovimientos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var f = dtgMovimientos.Rows[e.RowIndex];
            txtId_movimiento.Text = f.Cells[0].Value?.ToString();
            txtId_Lote.Text = f.Cells[1].Value?.ToString();
            txtId_Personal.Text = f.Cells[2].Value?.ToString();
            txtCantidad_Movimiento.Text = f.Cells[3].Value?.ToString();
            if (DateTime.TryParse(f.Cells[4].Value?.ToString(), out DateTime fecha))
                txtFecha_Movimiento.Text = fecha.ToString("yyyy-MM-dd HH:mm:ss");
            cbx_Movimiento.Text = f.Cells[5].Value?.ToString();
        }

        private void llenarCargo()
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
    }

}