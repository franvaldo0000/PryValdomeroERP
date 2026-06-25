using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PryValdomeroERP
{
   
    public partial class frmUsuario : Form
    {
        private clsConexionDB conexionDB = new clsConexionDB();
        private string usuarioLogueado;

        public frmUsuario(string usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
        }

        private void frmUsuario_Load(object sender, EventArgs e)
        {
            cmbPerfil.Items.Add("Admin");
            cmbPerfil.Items.Add("Vendedor");
            cmbPerfil.Items.Add("Supervisor");

            CargarUsuarios();

        }

        private void CargarUsuarios()
        {
            try
            {
                using (OleDbConnection conexion =
                    conexionDB.ObtenerConexion())
                {
                    conexion.Open();

                    string sql =
                        "SELECT IdUsuario, Nombre, Apellido, DNI, Usuario, Perfil, Activo " +
                        "FROM Usuario";

                    OleDbDataAdapter da =
                        new OleDbDataAdapter(sql, conexion);

                    DataTable tabla = new DataTable();

                    da.Fill(tabla);

                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void lblMail_Click(object sender, EventArgs e)
        {

        }

        private void lblRedSocial_Click(object sender, EventArgs e)
        {

        }

        private void txtMail_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTelefono_Click(object sender, EventArgs e)
        {

        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblProvincia_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbPerfil_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void gpbDatosPersonales_Enter(object sender, EventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            frmPrincipal principal = new frmPrincipal(usuarioLogueado);

            principal.Show();

            this.Close();
        }

        private void tmrHora_Tick(object sender, EventArgs e)
        {

        }

        private void tpDomicilio_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregarDomicilio_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardarDomicilio_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminarDomicilio_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {

        }

        private void cmbUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscarDatos_Click(object sender, EventArgs e)
        {

        }

        private void btnDarDeBaja_Click(object sender, EventArgs e)
        {

        }
    }
}
