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
    public partial class REGISTRO_LOTE : Form
    {
        public REGISTRO_LOTE()
        {
            InitializeComponent();
        }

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
                int idAlmacen = int.Parse(comboAlmacen.Text.Trim());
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
                int id = int.Parse(contadores.id);

                MovimientoService.RegistrarMovimientoSilencioso(
                    idLote: idLote,
                    idPersonal: id,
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

        private void button5_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            textID_Lote.Clear();
            textPeso.Clear();
            textCapacidad.Clear();
            textDisponible.Clear();
            comboEstado.SelectedIndex = -1;
            comboCalidad.SelectedIndex = -1;
            textID_Lote.Focus();
        }

        private void Listar_lotes()
        {
         
        }

        private void REGISTRO_LOTE_Load(object sender, EventArgs e)
        {

        }
    }
}
