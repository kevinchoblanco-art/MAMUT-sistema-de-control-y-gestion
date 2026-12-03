using SistemaLogin;
using System;
using System.Data;
using System.Data.SqlClient;

namespace MAMUT
{
    public static class MovimientoService
    {
        public static string GenerarSiguienteIdMovimiento(SqlConnection con)
        {
            const string query = @"SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(IdMovimiento, 3, 8) AS INT)), 0) + 1
                                   FROM MOVIMIENTO
                                   WHERE IdMovimiento LIKE 'MO%'";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                int siguienteNumero = Convert.ToInt32(cmd.ExecuteScalar());
                string nuevoId = "MO" + siguienteNumero;
                return nuevoId.Length <= 10 ? nuevoId : nuevoId.Substring(0, 10);
            }
        }

        public static bool RegistrarMovimientoSilencioso(
            string idLote,
            int idPersonal,
            decimal cantidadMovida,
            DateTime fechaMovimiento,
            string tipoMovimiento,
            string idMaterial = null,
            int? codReporte = null)
        {
            try
            {
                using (SqlConnection con = ConexionBD.Conectar())
                {
                    con.Open();

                    string nuevoIdMovimiento = GenerarSiguienteIdMovimiento(con);

                    const string query = @"INSERT INTO MOVIMIENTO
                                           (IdMovimiento, IdLote, IdMaterial, IdPersonal, COD_reporte, CantidadMovida, FechaMovimiento, TipoMovimiento)
                                           VALUES
                                           (@IdMovimiento, @IdLote, @IdMaterial, @IdPersonal, @COD_reporte, @CantidadMovida, @FechaMovimiento, @TipoMovimiento)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@IdMovimiento", SqlDbType.VarChar, 10).Value = nuevoIdMovimiento;
                        cmd.Parameters.Add("@IdLote", SqlDbType.VarChar, 10).Value =
                            string.IsNullOrWhiteSpace(idLote) ? (object)DBNull.Value : idLote.Trim();
                        cmd.Parameters.Add("@IdMaterial", SqlDbType.VarChar, 10).Value =
                            string.IsNullOrWhiteSpace(idMaterial) ? (object)DBNull.Value : idMaterial.Trim();
                        cmd.Parameters.Add("@IdPersonal", SqlDbType.Int).Value = idPersonal;
                        cmd.Parameters.Add("@COD_reporte", SqlDbType.Int).Value =
                            codReporte.HasValue ? (object)codReporte.Value : DBNull.Value;

                        SqlParameter pCantidad = cmd.Parameters.Add("@CantidadMovida", SqlDbType.Decimal);
                        pCantidad.Precision = 10;
                        pCantidad.Scale = 2;
                        pCantidad.Value = cantidadMovida;

                        cmd.Parameters.Add("@FechaMovimiento", SqlDbType.DateTime).Value = fechaMovimiento;
                        cmd.Parameters.Add("@TipoMovimiento", SqlDbType.VarChar, 30).Value = tipoMovimiento.Trim();

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
    }
}