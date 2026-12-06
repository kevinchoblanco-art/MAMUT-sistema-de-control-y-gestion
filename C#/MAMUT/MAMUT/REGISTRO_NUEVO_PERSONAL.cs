using SistemaLogin;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MAMUT
{
    public partial class REGISTRO_NUEVO_PERSONAL : Form
    {
     
        string conexionString = @"Server=TU_SERVIDOR;Database=TU_BASE_DE_DATOS;Integrated Security=True;";

        public REGISTRO_NUEVO_PERSONAL()
        {
            InitializeComponent();
            llenarCARGO();
        }

        private void REGISTRO_NUEVO_PERSONAL_Load(object sender, EventArgs e)
        {
          
            CONTRASEÑA.UseSystemPasswordChar = true;

            if (CARGO.Items.Count == 0)
            {
                CARGO.Items.AddRange(new string[] { "Administrador", "Vendedor", "Almacenero", "Cajero" });
            }
        }

       
        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            CONTRASEÑA.UseSystemPasswordChar = MOSTRAR.Checked;
        }

       
        private void chkActivo_CheckedChanged(object sender, EventArgs e)
        {
            ACTIVO.Text = ACTIVO.Checked ? "ACTIVO" : "INACTIVO";
        }

        
        private void SALIR_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GUARDAR_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NOMBRE.Text) ||
                string.IsNullOrWhiteSpace(APELLIDO_P.Text) ||
                string.IsNullOrWhiteSpace(APELLIDO_M.Text) ||
                CARGO.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(USUARIO.Text) ||
                string.IsNullOrWhiteSpace(CONTRASEÑA.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection con = ConexionBD.Conectar())
                {
                    con.Open();

                    string query = @"INSERT INTO PERSONAL 
                         (Nombre, Apellido_Paterno, Apellido_Materno, Cargo, Usuario, Password) 
                         VALUES 
                         (@Nombre, @ApellidoPaterno, @ApellidoMaterno, @Cargo, @Usuario, @Password)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", NOMBRE.Text.Trim());
                        cmd.Parameters.AddWithValue("@ApellidoPaterno", APELLIDO_P.Text.Trim());
                        cmd.Parameters.AddWithValue("@ApellidoMaterno", APELLIDO_M.Text.Trim());
                        cmd.Parameters.AddWithValue("@Cargo", CARGO.Text.Trim());
                        cmd.Parameters.AddWithValue("@Usuario", USUARIO.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", CONTRASEÑA.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Personal registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en la base de datos:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void llenarCARGO()
        {
            CARGO.Items.Clear();
            CARGO.DropDownStyle = ComboBoxStyle.DropDownList;

            CARGO.Items.Add("Tecnico de sistemas");
            CARGO.Items.Add("Encargado");
            CARGO.Items.Add("Supervisor");
            CARGO.Items.Add("Operador");
            CARGO.Items.Add("Almasenera");
        }

        private void MOSTRAR_CheckedChanged(object sender, EventArgs e)
        {
            CONTRASEÑA.UseSystemPasswordChar = !MOSTRAR.Checked;
        }

        private void ACTIVO_CheckedChanged(object sender, EventArgs e)
        {
            ACTIVO.Text = ACTIVO.Checked ? "ACTIVO" : "INACTIVO";
        }
    }
}
