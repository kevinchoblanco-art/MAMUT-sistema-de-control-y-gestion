using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MAMUT
{
    public partial class USUARIOS : Form
    {
        private readonly string cadenaConexion = "Data Source=DESKTOP-0TTAEMV;Initial Catalog=MAMUT;Integrated Security=True;TrustServerCertificate=True;";

        public USUARIOS()
        {
            InitializeComponent();
            txtContraseña.UseSystemPasswordChar = true;
            CargarUsuarios();
        }

        private void USUARIOS_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    string query = "SELECT * FROM PERSONAL";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dtgUsuarios.AutoGenerateColumns = true;
                    dtgUsuarios.Columns.Clear();
                    dtgUsuarios.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos de SQL Server:\n" + ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable ObtenerEsquemaTabla(SqlConnection con)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT TOP 0 * FROM PERSONAL", con);
            DataTable schema = new DataTable();
            da.FillSchema(schema, SchemaType.Source);
            return schema;
        }

        private object[] ObtenerDatosFormulario()
        {
            return new object[]
            {
                txtId_Persona.Text,
                txtNombre.Text,
                txtApellido_Paterno.Text,
                txtApellido_Materno.Text,
                cmbCargo.Text,
                txtUsuario.Text,
                txtContraseña.Text,
                checactivo.Checked
            };
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    con.Open();
                    DataTable schema = ObtenerEsquemaTabla(con);
                    object[] datos = ObtenerDatosFormulario();

                    var cols = new List<string>();
                    var vals = new List<string>();

                    using (SqlCommand cmd = new SqlCommand("", con))
                    {
                        // Si la primera columna es autoincremental (IDENTITY), se omite en el INSERT
                        int inicio = schema.Columns[0].AutoIncrement ? 1 : 0;

                        for (int i = inicio; i < schema.Columns.Count && i < datos.Length; i++)
                        {
                            string colName = schema.Columns[i].ColumnName;
                            cols.Add($"[{colName}]");
                            vals.Add($"@p{i}");
                            cmd.Parameters.AddWithValue($"@p{i}", datos[i]);
                        }

                        cmd.CommandText = $"INSERT INTO PERSONAL ({string.Join(", ", cols)}) VALUES ({string.Join(", ", vals)})";
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Usuario guardado correctamente.");
                CargarUsuarios();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar:\n" + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId_Persona.Text))
            {
                MessageBox.Show("Selecciona un usuario de la tabla primero.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    con.Open();
                    DataTable schema = ObtenerEsquemaTabla(con);
                    object[] datos = ObtenerDatosFormulario();

                    string colId = schema.Columns[0].ColumnName;
                    var sets = new List<string>();

                    using (SqlCommand cmd = new SqlCommand("", con))
                    {
                        for (int i = 1; i < schema.Columns.Count && i < datos.Length; i++)
                        {
                            string colName = schema.Columns[i].ColumnName;
                            sets.Add($"[{colName}] = @p{i}");
                            cmd.Parameters.AddWithValue($"@p{i}", datos[i]);
                        }

                        cmd.Parameters.AddWithValue("@id", txtId_Persona.Text);
                        cmd.CommandText = $"UPDATE PERSONAL SET {string.Join(", ", sets)} WHERE [{colId}] = @id";
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Usuario actualizado correctamente.");
                CargarUsuarios();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar:\n" + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Toma el ID de la caja de texto o directamente de la fila seleccionada en la tabla
            string id = txtId_Persona.Text;
            if (string.IsNullOrWhiteSpace(id) && dtgUsuarios.CurrentRow != null)
            {
                id = dtgUsuarios.CurrentRow.Cells[0].Value?.ToString();
            }

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Selecciona un usuario de la tabla primero.");
                return;
            }

            if (MessageBox.Show("¿Seguro que deseas eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM PERSONAL WHERE IdPersonal = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Usuario eliminado correctamente.");
                CargarUsuarios();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar:\n" + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => Limpiar();

        private void Limpiar()
        {
            txtId_Persona.Clear();
            txtNombre.Clear();
            txtApellido_Paterno.Clear();
            txtApellido_Materno.Clear();
            cmbCargo.SelectedIndex = -1;
            txtUsuario.Clear();
            txtContraseña.Clear();
            checactivo.Checked = false;
        }

        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e) =>
            txtContraseña.UseSystemPasswordChar = !checMostrarContraseña.Checked;

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var f = dtgUsuarios.Rows[e.RowIndex];
            txtId_Persona.Text = f.Cells[0].Value?.ToString();
            txtNombre.Text = f.Cells[1].Value?.ToString();
            txtApellido_Paterno.Text = f.Cells[2].Value?.ToString();
            txtApellido_Materno.Text = f.Cells[3].Value?.ToString();
            cmbCargo.Text = f.Cells[4].Value?.ToString();
            txtUsuario.Text = f.Cells[5].Value?.ToString();
            txtContraseña.Text = f.Cells[6].Value?.ToString();
            if (f.Cells.Count > 7)
            {
                checactivo.Checked = Convert.ToBoolean(f.Cells[7].Value ?? false);
            }
        }

        private void checMostrarContraseña_CheckedChanged(object sender, EventArgs e)
        {
            txtContraseña.UseSystemPasswordChar = !checMostrarContraseña.Checked;
        }

        private void checactivo_CheckedChanged(object sender, EventArgs e)
        {
            {
                checactivo.Text = checactivo.Checked ? "ACTIVO" : "INACTIVO";
            }
        }
    }
}