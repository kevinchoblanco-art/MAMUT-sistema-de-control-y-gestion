using SistemaLogin;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MAMUT
{
    public partial class REGISTRO_NUEVO_PROVEEDOR : Form
    {
        public REGISTRO_NUEVO_PROVEEDOR()
        {
            InitializeComponent();
            llenarTipoProvedor();
        }

        private void REGISTRO_NUEVO_PROVEEDOR_Load(object sender, EventArgs e)
        {
        }

        private void GUARDARREPO_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    if (conexion.State == ConnectionState.Closed)
                        conexion.Open();

                    string query = "INSERT INTO PROVEEDOR (Nombre, Direccion, Telefono, TipoProv) VALUES (@nombre, @direccion, @telefono, @tipo)";
                    SqlCommand cmd = new SqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@nombre", NOMBRE.Text);
                    cmd.Parameters.AddWithValue("@direccion", DIRECCION.Text);
                    cmd.Parameters.AddWithValue("@telefono", TELEFONO.Text);
                    cmd.Parameters.AddWithValue("@tipo", TIPO.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Proveedor agregado correctamente.");
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message);
            }
        }

        private void Limpiar()
        {
            NOMBRE.Clear();
            TELEFONO.Clear();
            DIRECCION.Clear();
            TIPO.SelectedIndex = -1;
        }

        private void llenarTipoProvedor()
        {
            TIPO.Items.Clear();
            TIPO.DropDownStyle = ComboBoxStyle.DropDownList;

            TIPO.Items.Add("Llantería");
            TIPO.Items.Add("Mecánico");
        }

        private void salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void COD_Click(object sender, EventArgs e)
        {

        }
    }
}
