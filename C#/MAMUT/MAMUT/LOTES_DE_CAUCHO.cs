//JOSE ARMANDO ARAJA GUTIERREZ
using SistemaLogin;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace MAMUT
{
    public partial class LOTES_DE_CAUCHO : Form
    {
       
        private readonly int _idPersonalActual;

        public LOTES_DE_CAUCHO() : this(1)
        {
        }

        public LOTES_DE_CAUCHO(int idPersonalActual)
        {
            InitializeComponent();
            _idPersonalActual = idPersonalActual;
        }

        private void LOTES_DE_CAUCHO_Load(object sender, EventArgs e)
        {
            lblIdPersonal.Text = _idPersonalActual.ToString();
            if (string.IsNullOrWhiteSpace(lblIdAlmacen.Text))
            {
                lblIdAlmacen.Text = "1";
            }

            // Opciones exactas según tu base de datos MAMUT
            if (comboCalidad.Items.Count == 0)
            {
                comboCalidad.Items.AddRange(new object[] { "Alta", "Media", "Baja" });
                comboCalidad.SelectedIndex = 0;
            }

            // Restricción CK_LOTE_Estado: solo permite 'Abierto' o 'Cerrado'
            if (comboEstado.Items.Count == 0)
            {
                comboEstado.Items.AddRange(new object[] { "Abierto", "Cerrado" });
                comboEstado.SelectedIndex = 0;
            }

            textCapacidad.Text = "500.00"; // Default definido en tu tabla SQL

            CargarAlmacenesEnCombo();
            Listar_lotes();
        }

        private void CargarAlmacenesEnCombo()
        {
            try
            {
                const string sql = "SELECT IdAlmacen, Nombre FROM ALMACEN";
                using (SqlConnection con = ConexionBD.Conectar())
                using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    comboAlmacen.DataSource = dt;
                    comboAlmacen.DisplayMember = "Nombre";
                    comboAlmacen.ValueMember = "IdAlmacen";
                }
            }
            catch
            {
                // Si aún no agregas comboAlmacen en el diseño, no detiene el formulario
            }
        }

        private void comboAlmacen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboAlmacen.SelectedValue != null && int.TryParse(comboAlmacen.SelectedValue.ToString(), out int idAlm))
            {
                lblIdAlmacen.Text = idAlm.ToString();
            }
        }

        // Calcula automáticamente DisponibleKg = CapacidadMaxKg - PesoKg mientras escribes
        private void CalcularDisponible()
        {
            if (decimal.TryParse(textCapacidad.Text.Trim(), out decimal cap) &&
                decimal.TryParse(textPeso.Text.Trim(), out decimal peso))
            {
                decimal disp = cap - peso;
                textDisponible.Text = (disp >= 0 ? disp : 0).ToString("0.00");
            }
        }

        private void textPeso_TextChanged(object sender, EventArgs e) => CalcularDisponible();
        private void textCapacidad_TextChanged(object sender, EventArgs e) => CalcularDisponible();

        // BOTÓN 1: REGISTRAR (CREATE)
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textID_Lote.Text))
                {
                    MessageBox.Show("Ingresa el ID del Lote (ej. L6).");
                    textID_Lote.Focus();
                    return;
                }

                string idLote = textID_Lote.Text.Trim();
                int idAlmacen = int.Parse(lblIdAlmacen.Text.Trim());
                decimal pesoKg = decimal.Parse(textPeso.Text.Trim());
                decimal capacidadMax = decimal.Parse(textCapacidad.Text.Trim());
                decimal disponible = string.IsNullOrWhiteSpace(textDisponible.Text)
                                     ? (capacidadMax - pesoKg)
                                     : decimal.Parse(textDisponible.Text.Trim());
                string estado = comboEstado.Text.Trim();

                // Validación previa para evitar violar CK_LOTE_Disponible en SQL
                if (pesoKg < 0 || disponible < 0 || disponible > capacidadMax)
                {
                    MessageBox.Show("El peso no puede superar la capacidad máxima ni ser negativo.");
                    return;
                }

                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    if (conexion.State != ConnectionState.Open)
                        conexion.Open();

                    const string sql = @"INSERT INTO LOTE_DE_CAUCHO 
                                        (IdLote, IdAlmacen, Calidad, PesoKg, CapacidadMaxKg, DisponibleKg, Estado) 
                                        VALUES (@IdLote, @IdAlmacen, @Calidad, @PesoKg, @CapacidadMax, @Disponible, @Estado)";

                    using (SqlCommand cmd = new SqlCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@IdLote", idLote);
                        cmd.Parameters.AddWithValue("@IdAlmacen", idAlmacen);
                        cmd.Parameters.AddWithValue("@Calidad", comboCalidad.Text.Trim());
                        cmd.Parameters.AddWithValue("@PesoKg", pesoKg);
                        cmd.Parameters.AddWithValue("@CapacidadMax", capacidadMax);
                        cmd.Parameters.AddWithValue("@Disponible", disponible);
                        cmd.Parameters.AddWithValue("@Estado", estado);

                        cmd.ExecuteNonQuery();
                    }
                }

                MovimientoService.RegistrarMovimientoSilencioso(
                    idLote: idLote,
                    idPersonal: _idPersonalActual,
                    cantidadMovida: pesoKg,
                    fechaMovimiento: DateTime.Now,
                    tipoMovimiento: "Ingreso"
                );

                MessageBox.Show("Lote registrado correctamente.");
                LimpiarCampos();
                Listar_lotes();
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifica que Peso, Capacidad Máxima y Disponible sean valores numéricos válidos.");
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Ese ID de Lote ya existe. Usa otro código (ej. L6).");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message);
            }
        }

        // LISTAR LOTES (READ)
        private void Listar_lotes()
        {
            try
            {
                const string sql = "SELECT IdLote, IdAlmacen, Calidad, PesoKg, CapacidadMaxKg, DisponibleKg, Estado FROM LOTE_DE_CAUCHO";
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

        // BOTÓN 2: ACTUALIZAR (UPDATE)
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textID_Lote.Text))
                {
                    MessageBox.Show("Selecciona o escribe el ID del Lote a actualizar.");
                    return;
                }

                decimal pesoKg = decimal.Parse(textPeso.Text.Trim());
                decimal capacidadMax = decimal.Parse(textCapacidad.Text.Trim());
                decimal disponible = decimal.Parse(textDisponible.Text.Trim());

                if (pesoKg < 0 || disponible < 0 || disponible > capacidadMax)
                {
                    MessageBox.Show("Verifica los valores: Disponible debe estar entre 0 y Capacidad Máxima.");
                    return;
                }

                using (SqlConnection con = ConexionBD.Conectar())
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    const string sql = @"UPDATE LOTE_DE_CAUCHO 
                                        SET IdAlmacen = @alm, 
                                            Calidad = @cal, 
                                            PesoKg = @peso, 
                                            CapacidadMaxKg = @cap, 
                                            DisponibleKg = @disp, 
                                            Estado = @est 
                                        WHERE IdLote = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", textID_Lote.Text.Trim());
                        cmd.Parameters.AddWithValue("@alm", int.Parse(lblIdAlmacen.Text.Trim()));
                        cmd.Parameters.AddWithValue("@cal", comboCalidad.Text.Trim());
                        cmd.Parameters.AddWithValue("@peso", pesoKg);
                        cmd.Parameters.AddWithValue("@cap", capacidadMax);
                        cmd.Parameters.AddWithValue("@disp", disponible);
                        cmd.Parameters.AddWithValue("@est", comboEstado.Text.Trim());

                        int filas = cmd.ExecuteNonQuery();
                        if (filas > 0)
                            MessageBox.Show("Lote actualizado correctamente.");
                        else
                            MessageBox.Show("No se encontró ese ID de Lote.");
                    }
                }

                Listar_lotes();
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifica que Peso, Capacidad y Disponible sean números válidos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message);
            }
        }

        // BOTÓN 4: CONSULTAR POR ID_LOTE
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

                using (SqlConnection con = ConexionBD.Conectar())
                {
                    const string sql = "SELECT * FROM LOTE_DE_CAUCHO WHERE IdLote = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", textID_Lote.Text.Trim());

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                DataRow fila = dt.Rows[0];
                                lblIdAlmacen.Text = fila["IdAlmacen"].ToString();
                                comboCalidad.Text = fila["Calidad"].ToString();
                                textPeso.Text = fila["PesoKg"].ToString();
                                textCapacidad.Text = fila["CapacidadMaxKg"].ToString();
                                textDisponible.Text = fila["DisponibleKg"].ToString();
                                comboEstado.Text = fila["Estado"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No se encontró ese lote.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        // BOTÓN 3: ELIMINAR (DELETE)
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
                    "¿Seguro que deseas eliminar este lote?\n(Nota: No se podrá eliminar si ya tiene movimientos o materiales asociados)",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmacion != DialogResult.Yes)
                    return;

                using (SqlConnection con = ConexionBD.Conectar())
                {
                    const string sql = "DELETE FROM LOTE_DE_CAUCHO WHERE UPPER(LTRIM(RTRIM(IdLote))) = UPPER(@id)";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", textID_Lote.Text.Trim());

                        con.Open();
                        int filas = cmd.ExecuteNonQuery();

                        if (filas > 0)
                        {
                            MessageBox.Show("Lote eliminado correctamente.");
                            LimpiarCampos();
                            Listar_lotes();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró ese ID_Lote para eliminar.");
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("No se puede eliminar este lote porque ya está registrado en la tabla GENERA o MOVIMIENTO.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        // BOTÓN 5: LIMPIAR
        private void button5_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            textID_Lote.Clear();
            comboCalidad.SelectedIndex = 0;
            textPeso.Clear();
            textCapacidad.Text = "500.00";
            textDisponible.Clear();
            comboEstado.SelectedIndex = 0;
            textID_Lote.Focus();
        }

        // AL HACER CLIC EN UNA FILA DE LA TABLA, CARGA TODOS LOS DATOS
        private void DBGLotes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = DBGLotes.Rows[e.RowIndex];
                textID_Lote.Text = fila.Cells["IdLote"].Value?.ToString();
                lblIdAlmacen.Text = fila.Cells["IdAlmacen"].Value?.ToString();
                comboCalidad.Text = fila.Cells["Calidad"].Value?.ToString();
                textPeso.Text = fila.Cells["PesoKg"].Value?.ToString();
                textCapacidad.Text = fila.Cells["CapacidadMaxKg"].Value?.ToString();
                textDisponible.Text = fila.Cells["DisponibleKg"].Value?.ToString();
                comboEstado.Text = fila.Cells["Estado"].Value?.ToString();
            }
        }

        private void DBGLotes_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void lblIdPersonal_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboAlmacen_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void label3_Click_2(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_3(object sender, EventArgs e)
        {

        }
    }
}