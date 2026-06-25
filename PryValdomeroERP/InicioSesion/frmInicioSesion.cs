//@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\ValdomeroERP.accdb";
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace PryValdomeroERP
{
    public partial class frmInicioSesion : Form
    {
        //Colocamos las clases de conexión a la base de datos y de auditoría
        private clsConexionDB conexionDB = new clsConexionDB();
        int intentosFallidos = 0;

        public frmInicioSesion()
        {
            InitializeComponent();
        }

        private void frmInicioSesion_Load(object sender, EventArgs e)
        {
            txtContrasenia.UseSystemPasswordChar = true;
            txtUsuario.Clear();
            txtContrasenia.Clear();
            txtUsuario.Focus();

        }

        private void chbVerContrasenia_CheckedChanged(object sender, EventArgs e)
        {
            if (chbVerContrasenia.Checked)
            {
                txtContrasenia.UseSystemPasswordChar = false;
            }
            else
            {
                txtContrasenia.UseSystemPasswordChar = true;
            }
        }


        private void btnIngresar_Click(object sender, EventArgs e)
        {
            {
                string usuario = txtUsuario.Text.Trim();
                string contrasenia = txtContrasenia.Text.Trim();

                if (usuario == "" || contrasenia == "")
                {
                    MessageBox.Show(
                        "Debe completar Usuario y Contraseña.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                try
                {
                    using (OleDbConnection conexion = conexionDB.ObtenerConexion())
                    {
                        conexion.Open();

                        string consulta =
                            "SELECT Usuario, Activo, Perfil " +
                            "FROM Usuario " +
                            "WHERE Usuario = ? AND Contrasenia = ?";

                        using (OleDbCommand cmd = new OleDbCommand(consulta, conexion))
                        {
                            cmd.Parameters.AddWithValue("@Usuario", usuario);
                            cmd.Parameters.AddWithValue("@Contrasenia", contrasenia);

                            using (OleDbDataReader lector = cmd.ExecuteReader())
                            {
                                if (lector.Read())
                                {
                                    bool activo = Convert.ToBoolean(lector["Activo"]);
                                    string nombreUsuario = lector["Usuario"].ToString();
                                    string perfil = lector["Perfil"].ToString();

                                    if (activo)
                                    {
                                        // Registrar inicio de sesión en auditoría
                                        RegistrarSesion(nombreUsuario, perfil, "Exitoso");

                                        // Pasar el usuario al frmPrincipal
                                        frmPrincipal principal = new frmPrincipal(nombreUsuario);
                                        principal.Show();
                                        this.Hide();
                                    }
                                    else
                                    {
                                        MessageBox.Show(
                                            "El usuario se encuentra inactivo.",
                                            "Acceso Denegado",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Warning);

                                        LimpiarControles();
                                    }
                                }
                                else
                                {
                                    intentosFallidos++;

                                    // Registrar intento fallido en auditoría
                                    RegistrarSesion(usuario, "Desconocido", "Fallido", intentosFallidos);

                                    MessageBox.Show(
                                        "Usuario o contraseña incorrectos.\n" +
                                        "Intento " + intentosFallidos + " de 4.",
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);

                                    LimpiarControles();

                                    if (intentosFallidos >= 4)
                                    {
                                        MessageBox.Show(
                                            "Ha superado la cantidad máxima de intentos.\nLa aplicación se cerrará.",
                                            "Sistema",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Stop);

                                        Application.Exit();
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RegistrarSesion(string usuario, string perfil, string estado, int intentos = 0)
        {
            try
            {
                using (OleDbConnection conexion = conexionDB.ObtenerConexion())
                {
                    conexion.Open();

                    string sql = "INSERT INTO [Auditoria-Sesión] (Usuario, Perfil, Intentos, FechaHora) VALUES (?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@Usuario", usuario);
                        cmd.Parameters.AddWithValue("@Perfil", perfil);
                        cmd.Parameters.AddWithValue("@Intentos", intentos);
                        cmd.Parameters.AddWithValue("@FechaHora", DateTime.Now);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // No mostramos el error para no interrumpir el flujo principal
                // pero podríamos registrarlo en un log
                Console.WriteLine("Error al registrar sesión: " + ex.Message);
            }
        }



        private void LimpiarControles()
        {
            txtUsuario.Clear();
            txtContrasenia.Clear();

            txtUsuario.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta;

            respuesta = MessageBox.Show(
                "¿Desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        
        
    }
}





