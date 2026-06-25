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
    public partial class frmPrincipal : Form
    {
        private string usuarioLogueado;
        private string perfilUsuario;


        public frmPrincipal(string usuario)
        {
            InitializeComponent();

            
            usuarioLogueado = usuario;
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            ObtenerPerfilUsuario();

            lblBienvenido.Text = "Bienvenido: " + usuarioLogueado;
            lblPerfil.Text = "Perfil: " + perfilUsuario;

            lblEstadoConexion.Text = usuarioLogueado + " conectado";
            lblEstadoConexion.ForeColor = Color.Green;

            lblHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void ObtenerPerfilUsuario()
        {
            try
            {
                clsConexionDB conexionDB = new clsConexionDB();
                using (OleDbConnection conexion = conexionDB.ObtenerConexion())
                {
                    conexion.Open();

                    string sql = "SELECT Perfil FROM Usuario WHERE Usuario = ?";
                    using (OleDbCommand cmd = new OleDbCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Usuario", usuarioLogueado);
                        object resultado = cmd.ExecuteScalar();

                        if (resultado != null)
                        {
                            perfilUsuario = resultado.ToString();
                        }
                        else
                        {
                            perfilUsuario = "Sin perfil asignado";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                perfilUsuario = "Error al obtener perfil";
                MessageBox.Show("Error al obtener perfil: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
             "¿Desea cerrar la sesión actual?",
             "Cerrar Sesión",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Question,
             MessageBoxDefaultButton.Button2);

            if (respuesta == DialogResult.Yes)
            {
                // Registrar cierre de sesión en auditoría
                RegistrarAuditoria(usuarioLogueado, perfilUsuario, "Cerrar Sesión", "frmPrincipal");

                lblEstadoConexion.Text = "No conectado";
                lblEstadoConexion.ForeColor = Color.Red;

                frmInicioSesion frm = new frmInicioSesion();
                frm.Show();
                this.Close();
            }
        }

        private void RegistrarAuditoria(string usuario, string perfil, string accion, string formulario)
        {
            try
            {
                clsConexionDB conexionDB = new clsConexionDB();
                using (OleDbConnection conexion = conexionDB.ObtenerConexion())
                {
                    conexion.Open();

                    // Usar el nombre correcto de la tabla con guión
                    string sql = "INSERT INTO [Auditoria-Movimientos] (Usuario, Perfil, Accion, FechaHora, Formulario) VALUES (?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Usuario", usuario);
                        cmd.Parameters.AddWithValue("@Perfil", perfil);
                        cmd.Parameters.AddWithValue("@Accion", accion);
                        cmd.Parameters.AddWithValue("@FechaHora", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Formulario", formulario);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // No mostramos el error para no interrumpir el flujo
                Console.WriteLine("Error al registrar auditoría: " + ex.Message);
            }
        }



        private void btnConsultarDatos_Click(object sender, EventArgs e)
        {
            frmUsuarios usuarios = new frmUsuarios(usuarioLogueado);

            usuarios.Show();

            this.Close();
        }

        private void btnDatosUsuario_Click(object sender, EventArgs e)
        {
            RegistrarAuditoria(usuarioLogueado, perfilUsuario, "Acceder a Usuarios", "frmPrincipal");
            frmUsuario usuario = new frmUsuario(usuarioLogueado);
            usuario.Show();
            this.Close();
        }

        private void btnVerAuditoria_Click(object sender, EventArgs e)
        {
            frmAuditoria auditoria = new frmAuditoria(usuarioLogueado);

            auditoria.Show();

            this.Close();
        }

        private void btnGestionPerfiles_Click(object sender, EventArgs e)
        {
            frmGestionPerfiles perfiles = new frmGestionPerfiles(usuarioLogueado);

            perfiles.Show();

            this.Close();
        }

        private void tmrHora_Tick(object sender, EventArgs e)
        {
            lblHora.Text =
                   DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void lblHora_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {

        }

        private void btnEditarUsuario_Click(object sender, EventArgs e)
        {

        }
    }
}
