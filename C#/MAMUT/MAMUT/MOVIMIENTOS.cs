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

        private DataTable ObtenerEsquemaTabla(SqlConnection con)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT TOP 0 * FROM MOVIMIENTO", con);
            DataTable schema = new DataTable();
            da.FillSchema(schema, SchemaType.Source);
            return schema;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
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
                    DataTable schema = ObtenerEsquemaTabla(con);

                    object[] datos = {
                        txtId_movimiento.Text,
                        txtId_Lote.Text,
                        txtId_Personal.Text,
                        cantidad,
                        txtFecha_Movimiento.Text,
                        cbx_Movimiento.Text
                    };

                    var cols = new List<string>();
                    var vals = new List<string>();

                    using (SqlCommand cmd = new SqlCommand("", con))
                    {
                        // Si la primera columna es IDENTITY, se omite en el INSERT
                        int inicio = schema.Columns[0].AutoIncrement ? 1 : 0;
                        for (int i = inicio; i < schema.Columns.Count && i < datos.Length; i++)
                        {
                            cols.Add($"[{schema.Columns[i].ColumnName}]");
                            vals.Add($"@p{i}");
                            cmd.Parameters.AddWithValue($"@p{i}", datos[i]);
                        }

                        cmd.CommandText = $"INSERT INTO MOVIMIENTO ({string.Join(", ", cols)}) VALUES ({string.Join(", ", vals)})";
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Movimiento guardado.");
                CargarMovimientos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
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
                    DataTable schema = ObtenerEsquemaTabla(con);

                    object[] datos = {
                        id,
                        txtId_Lote.Text,
                        txtId_Personal.Text,
                        cantidad,
                        txtFecha_Movimiento.Text,
                    cbx_Movimiento.Text
                    };

                    string colId = schema.Columns[0].ColumnName;
                    var sets = new List<string>();

                    using (SqlCommand cmd = new SqlCommand("", con))
                    {
                        for (int i = 1; i < schema.Columns.Count && i < datos.Length; i++)
                        {
                            sets.Add($"[{schema.Columns[i].ColumnName}] = @p{i}");
                            cmd.Parameters.AddWithValue($"@p{i}", datos[i]);
                        }

                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.CommandText = $"UPDATE MOVIMIENTO SET {string.Join(", ", sets)} WHERE [{colId}] = @id";
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Movimiento actualizado.");
                CargarMovimientos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string id = txtId_movimiento.Text;
            if (string.IsNullOrWhiteSpace(id) && dtgMovimientos.CurrentRow != null)
                id = dtgMovimientos.CurrentRow.Cells[0].Value?.ToString();

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Selecciona un movimiento de la tabla primero.");
                return;
            }

            if (MessageBox.Show("¿Seguro que deseas eliminar este movimiento?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection con = ConexionBD.Conectar())
                {
                    con.Open();
                    string colId = ObtenerEsquemaTabla(con).Columns[0].ColumnName;

                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM MOVIMIENTO WHERE [{colId}] = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Movimiento eliminado.");
                CargarMovimientos();
                Limpiar();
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
            cbx_Movimiento.Items.Clear(); // Evita que se dupliquen los cargos
            cbx_Movimiento.DropDownStyle = ComboBoxStyle.DropDownList; // Solo permite elegir de la lista, sin escribir encima

            cbx_Movimiento.Items.Add("Ingreso");
            cbx_Movimiento.Items.Add("Traslado");
            cbx_Movimiento.Items.Add("Salida");
          
        }
    }

}