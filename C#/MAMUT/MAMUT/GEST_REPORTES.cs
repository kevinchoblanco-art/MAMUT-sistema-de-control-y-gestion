//KEVIN CHOQUETARQUI BLANCO

using SistemaLogin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace MAMUT
{
    public partial class GEST_REPORTES : Form
    {
        private DataTable tablaReporte;
        private string tituloReporte;
        private string filtroReporte;
        private string resumenReporte;
        private int filaReporte;
        private int paginaReporte;

        public GEST_REPORTES()
        {
            InitializeComponent();
            ConfigurarControles();
        }

        private void ConfigurarControles()
        {
            dgvReporte.ReadOnly = true;
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            cmbTipoMov.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoMov.Items.Clear();
            cmbTipoMov.Items.AddRange(new object[] { "TODOS", "Ingreso", "Traslado", "Salida" });
            cmbTipoMov.SelectedIndex = 0;

            chkFecha.Checked = false;
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            dtpDesde.Enabled = false;
            dtpHasta.Enabled = false;

            lblResumen.Text = "";
        }

        private bool GenerarReporte(string sql, string titulo, string filtro, params SqlParameter[] parametros)
        {
            MostrarResumen("");

            try
            {
                using (SqlConnection cn = ConexionBD.Conectar())
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    if (parametros != null && parametros.Length > 0)
                        cmd.Parameters.AddRange(parametros);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        tablaReporte = new DataTable();
                        da.Fill(tablaReporte);
                    }
                }

                dgvReporte.DataSource = tablaReporte;
                tituloReporte = titulo;
                filtroReporte = filtro;
                return true;
            }
            catch (Exception ex)
            {
                tablaReporte = null;
                dgvReporte.DataSource = null;
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        private void MostrarResumen(string texto)
        {
            resumenReporte = texto;
            lblResumen.Text = texto;
        }

        private bool FechasValidas()
        {
            if (chkFecha.Checked && dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha DESDE no puede ser mayor que la fecha HASTA.");
                return false;
            }
            return true;
        }

        private void AgregarFiltroFecha(string columna, List<string> condiciones, List<SqlParameter> parametros)
        {
            if (!chkFecha.Checked) return;

            condiciones.Add(columna + " BETWEEN @desde AND @hasta");
            parametros.Add(new SqlParameter("@desde", SqlDbType.Date) { Value = dtpDesde.Value.Date });
            parametros.Add(new SqlParameter("@hasta", SqlDbType.Date) { Value = dtpHasta.Value.Date });
        }

        private string ArmarWhere(List<string> condiciones)
        {
            return condiciones.Count > 0 ? " WHERE " + string.Join(" AND ", condiciones) : "";
        }

        private string TextoFiltroFecha()
        {
            return chkFecha.Checked
                ? "Del " + dtpDesde.Value.ToString("dd/MM/yyyy") + " al " + dtpHasta.Value.ToString("dd/MM/yyyy")
                : "";
        }

        private double Suma(DataTable t, string columna)
        {
            object r = t.Compute("SUM([" + columna + "])", "");
            return (r == null || r == DBNull.Value) ? 0 : Convert.ToDouble(r);
        }

        private int Contar(string columna, string valor)
        {
            return tablaReporte.Select("[" + columna + "] = '" + valor + "'").Length;
        }

        private void btnMaterial_Click(object sender, EventArgs e)
        {
            if (!FechasValidas()) return;

            var condiciones = new List<string>();
            var parametros = new List<SqlParameter>();
            AgregarFiltroFecha("m.FechaRecep", condiciones, parametros);

            string sql = "SELECT m.IdMaterial AS [Código], p.Nombre AS Proveedor, " +
                         "m.TipoMaterial AS Tipo, m.Estado, m.CantidadLlantas AS Llantas, " +
                         "m.CantidadKg AS Kg, a.Nombre AS [Almacén], per.Usuario AS [Recibido por], " +
                         "CONVERT(varchar(10), m.FechaRecep, 103) AS Fecha " +
                         "FROM MATERIAL m " +
                         "LEFT JOIN PROVEEDOR p ON p.IdProveedor = m.IdProveedor " +
                         "LEFT JOIN ALMACEN a ON a.IdAlmacen = m.IdAlmacen " +
                         "LEFT JOIN PERSONAL per ON per.IdPersonal = m.IdPersonal" +
                         ArmarWhere(condiciones) +
                         " ORDER BY m.FechaRecep DESC, m.IdMaterial DESC";

            if (GenerarReporte(sql, "MATERIAL INGRESADO", TextoFiltroFecha(), parametros.ToArray()))
            {
                MostrarResumen("Ingresos de material: " + tablaReporte.Rows.Count
                    + "  |  Llantas: " + Suma(tablaReporte, "Llantas").ToString("N0")
                    + "  |  Material: " + Suma(tablaReporte, "Kg").ToString("N2") + " kg");
            }
        }

        private void btnLotes_Click(object sender, EventArgs e)
        {
            if (!FechasValidas()) return;

            var condiciones = new List<string>();
            var parametros = new List<SqlParameter>();
            AgregarFiltroFecha("g.FechaElabo", condiciones, parametros);

            string sql = "SELECT l.IdLote AS Lote, a.Nombre AS [Almacén], l.Calidad, " +
                         "l.PesoKg AS [Peso Kg], l.CapacidadMaxKg AS [Capacidad Kg], " +
                         "l.DisponibleKg AS [Disponible Kg], l.Estado, g.IdMaterial AS Material, " +
                         "CONVERT(varchar(10), g.FechaElabo, 103) AS [Elaboración] " +
                         "FROM LOTE_DE_CAUCHO l " +
                         "LEFT JOIN ALMACEN a ON a.IdAlmacen = l.IdAlmacen " +
                         "LEFT JOIN GENERA g ON g.IdLote = l.IdLote" +
                         ArmarWhere(condiciones) +
                         " ORDER BY g.FechaElabo DESC, l.IdLote";

            if (GenerarReporte(sql, "LOTES DE CAUCHO GENERADOS", TextoFiltroFecha(), parametros.ToArray()))
            {
                DataTable lotes = tablaReporte.DefaultView.ToTable(true, "Lote", "Peso Kg");

                MostrarResumen("Lotes generados: " + lotes.Rows.Count
                    + "  |  Peso total: " + Suma(lotes, "Peso Kg").ToString("N2") + " kg");
            }
        }

        private void btnAlmacenes_Click(object sender, EventArgs e)
        {
            string sql = "SELECT a.IdAlmacen AS [Código], a.Nombre, a.Ubicacion AS [Ubicación], " +
                         "a.CapacidadMaxKg AS [Capacidad Kg], a.OcupadoKg AS [Ocupado Kg], " +
                         "(a.CapacidadMaxKg - a.OcupadoKg) AS [Libre Kg], " +
                         "CAST(CASE WHEN a.CapacidadMaxKg = 0 THEN 0 " +
                         "ELSE a.OcupadoKg * 100.0 / a.CapacidadMaxKg END AS decimal(5,1)) AS [% Ocupado] " +
                         "FROM ALMACEN a ORDER BY a.IdAlmacen";

            if (GenerarReporte(sql, "CAPACIDAD DE ALMACENES", ""))
            {
                double capacidad = Suma(tablaReporte, "Capacidad Kg");
                double ocupado = Suma(tablaReporte, "Ocupado Kg");

                MostrarResumen("Capacidad total: " + capacidad.ToString("N2") + " kg"
                    + "  |  Ocupado: " + ocupado.ToString("N2") + " kg"
                    + "  |  Libre: " + (capacidad - ocupado).ToString("N2") + " kg");
            }
        }

        private void btnMovimientos_Click(object sender, EventArgs e)
        {
            if (!FechasValidas()) return;

            var condiciones = new List<string>();
            var parametros = new List<SqlParameter>();
            AgregarFiltroFecha("CAST(mo.FechaMovimiento AS date)", condiciones, parametros);

            string filtro = TextoFiltroFecha();

            if (cmbTipoMov.SelectedIndex > 0)
            {
                condiciones.Add("mo.TipoMovimiento = @tipo");
                parametros.Add(new SqlParameter("@tipo", SqlDbType.VarChar, 30) { Value = cmbTipoMov.Text });
                filtro = ("Tipo: " + cmbTipoMov.Text + "   " + filtro).Trim();
            }

            string sql = "SELECT mo.IdMovimiento AS [Código], mo.TipoMovimiento AS Tipo, " +
                         "mo.IdLote AS Lote, mo.IdMaterial AS Material, mo.CantidadMovida AS Cantidad, " +
                         "per.Usuario AS [Registrado por], mo.COD_reporte AS Reporte, " +
                         "CONVERT(varchar(10), mo.FechaMovimiento, 103) + ' ' + " +
                         "CONVERT(varchar(5), mo.FechaMovimiento, 108) AS Fecha " +
                         "FROM MOVIMIENTO mo " +
                         "LEFT JOIN PERSONAL per ON per.IdPersonal = mo.IdPersonal" +
                         ArmarWhere(condiciones) +
                         " ORDER BY mo.FechaMovimiento DESC";

            if (GenerarReporte(sql, "MOVIMIENTOS REGISTRADOS", filtro, parametros.ToArray()))
            {
                MostrarResumen("Movimientos: " + tablaReporte.Rows.Count
                    + "  |  Ingresos: " + Contar("Tipo", "Ingreso")
                    + "  |  Traslados: " + Contar("Tipo", "Traslado")
                    + "  |  Salidas: " + Contar("Tipo", "Salida"));
            }
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            string sql = "SELECT IdPersonal AS [Código], Nombre, Apellido_Paterno AS [Ap. Paterno], " +
                         "Apellido_Materno AS [Ap. Materno], Cargo, Usuario " +
                         "FROM PERSONAL ORDER BY IdPersonal";

            if (GenerarReporte(sql, "USUARIOS DEL SISTEMA", ""))
            {
                MostrarResumen("Usuarios registrados: " + tablaReporte.Rows.Count);
            }
        }

        private void btnErrores_Click(object sender, EventArgs e)
        {
            CargarReportesGuardados("REPORTES DE ERROR DE SISTEMA",
                "r.Tipo_de_reporte = 'REPORTE DE ERROR DE SISTEMA'", true);
        }

        private void btnObservaciones_Click(object sender, EventArgs e)
        {
            CargarReportesGuardados("OBSERVACIONES (MATERIAL, LOTE Y PROVEEDOR)",
                "r.Tipo_de_reporte IN ('REPORTE DE MATERIAL','REPORTE DE LOTE','REPORTE DE PROVEEDOR')", false);
        }

        private void CargarReportesGuardados(string titulo, string condicionTipo, bool sonErrores)
        {
            if (!FechasValidas()) return;

            var condiciones = new List<string> { condicionTipo };
            var parametros = new List<SqlParameter>();
            AgregarFiltroFecha("r.Fecha", condiciones, parametros);

            string sql = "SELECT r.COD_reporte AS [Código], r.usuario AS Usuario, " +
                         "r.Tipo_de_reporte AS Tipo, r.nombre_de_reporte AS Nombre, " +
                         "r.detalle_de_reporte AS Detalle, " +
                         "CONVERT(varchar(10), r.Fecha, 103) AS Fecha " +
                         "FROM REPORTES r" +
                         ArmarWhere(condiciones) +
                         " ORDER BY r.Fecha DESC, r.COD_reporte DESC";

            if (GenerarReporte(sql, titulo, TextoFiltroFecha(), parametros.ToArray()))
            {
                if (sonErrores)
                {
                    MostrarResumen("Reportes de error de sistema: " + tablaReporte.Rows.Count);
                }
                else
                {
                    MostrarResumen("Observaciones: " + tablaReporte.Rows.Count
                        + "  |  Material: " + Contar("Tipo", "REPORTE DE MATERIAL")
                        + "  |  Lote: " + Contar("Tipo", "REPORTE DE LOTE")
                        + "  |  Proveedor: " + Contar("Tipo", "REPORTE DE PROVEEDOR"));
                }
            }
        }

        private void chkFecha_CheckedChanged(object sender, EventArgs e)
        {
            dtpDesde.Enabled = chkFecha.Checked;
            dtpHasta.Enabled = chkFecha.Checked;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (tablaReporte == null || tablaReporte.Rows.Count == 0)
            {
                MessageBox.Show("Primero genere un reporte con datos");
                return;
            }

            try
            {
                using (PrintDocument documento = new PrintDocument())
                {
                    documento.DocumentName = tituloReporte;
                    documento.DefaultPageSettings.Landscape = true;
                    documento.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);

                    documento.BeginPrint += (s, args) =>
                    {
                        filaReporte = 0;
                        paginaReporte = 1;
                    };
                    documento.PrintPage += DibujarReporte;

                    using (PrintPreviewDialog vista = new PrintPreviewDialog())
                    {
                        vista.Document = documento;
                        vista.Width = 1000;
                        vista.Height = 700;
                        vista.ShowDialog();
                    }

                    using (PrintDialog imprimir = new PrintDialog())
                    {
                        imprimir.Document = documento;
                        if (imprimir.ShowDialog() == DialogResult.OK)
                            documento.Print();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al imprimir: " + ex.Message);
            }
        }

        private float[] CalcularAnchos(float anchoTotal)
        {
            int columnas = tablaReporte.Columns.Count;
            float[] pesos = new float[columnas];
            float suma = 0;

            for (int j = 0; j < columnas; j++)
            {
                int largo = tablaReporte.Columns[j].ColumnName.Length;
                int limite = Math.Min(tablaReporte.Rows.Count, 50);

                for (int i = 0; i < limite; i++)
                    largo = Math.Max(largo, tablaReporte.Rows[i][j].ToString().Length);

                pesos[j] = Math.Max(6, Math.Min(largo, 40));
                suma += pesos[j];
            }

            float[] anchos = new float[columnas];
            for (int j = 0; j < columnas; j++)
                anchos[j] = anchoTotal * pesos[j] / suma;

            return anchos;
        }

        private void DibujarReporte(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            int columnas = tablaReporte.Columns.Count;
            float[] anchos = CalcularAnchos(e.MarginBounds.Width);
            float alto = 32;

            using (Font titulo = new Font("Arial", 16, FontStyle.Bold))
            using (Font normal = new Font("Arial", 9))
            using (Font negrita = new Font("Arial", 9, FontStyle.Bold))
            using (StringFormat formato = new StringFormat())
            {
                formato.Trimming = StringTrimming.EllipsisCharacter;

                g.DrawString("MAMUT", titulo, Brushes.DarkOrange, x, y);
                y += 35;
                g.DrawString(tituloReporte, negrita, Brushes.Black, x, y);
                y += 20;
                g.DrawString("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm")
                    + "     Usuario: " + contadores.usuario, normal, Brushes.Black, x, y);
                y += 18;
                if (!string.IsNullOrEmpty(filtroReporte))
                {
                    g.DrawString("Filtro: " + filtroReporte, normal, Brushes.Black, x, y);
                    y += 18;
                }
                if (!string.IsNullOrEmpty(resumenReporte))
                {
                    g.DrawString(resumenReporte, negrita, Brushes.Black, x, y);
                    y += 18;
                }
                y += 8;

                float px = x;
                for (int j = 0; j < columnas; j++)
                {
                    g.FillRectangle(Brushes.LightGray, px, y, anchos[j], alto);
                    g.DrawRectangle(Pens.Gray, px, y, anchos[j], alto);
                    g.DrawString(tablaReporte.Columns[j].ColumnName,
                        negrita, Brushes.Black,
                        new RectangleF(px + 3, y + 3, anchos[j] - 6, alto - 6),
                        formato);
                    px += anchos[j];
                }
                y += alto;

                while (filaReporte < tablaReporte.Rows.Count &&
                       y + alto <= e.MarginBounds.Bottom - 45)
                {
                    px = x;
                    for (int j = 0; j < columnas; j++)
                    {
                        g.DrawRectangle(Pens.Gray, px, y, anchos[j], alto);
                        g.DrawString(tablaReporte.Rows[filaReporte][j].ToString(),
                            normal, Brushes.Black,
                            new RectangleF(px + 3, y + 3, anchos[j] - 6, alto - 6),
                            formato);
                        px += anchos[j];
                    }
                    y += alto;
                    filaReporte++;
                }

                g.DrawString("Total de registros: " + tablaReporte.Rows.Count,
                    normal, Brushes.Black, x, e.MarginBounds.Bottom - 35);
                g.DrawString("Página: " + paginaReporte, normal, Brushes.Black,
                    x, e.MarginBounds.Bottom - 18);
            }

            e.HasMorePages = filaReporte < tablaReporte.Rows.Count;
            paginaReporte++;
        }
    }
}