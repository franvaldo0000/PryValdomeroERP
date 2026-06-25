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

namespace PryValdomeroERP//
{
    public partial class frmUsuarios : Form
    {

        private clsConexionDB conexionDB = new clsConexionDB();
        private string usuarioLogueado;
        private int idUsuarioSeleccionado = 0;

        public frmUsuarios(string usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;

        }
       

        
        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            CargarPerfiles();
            CargarUsuarios();
            CargarComboUsuarios();
            LimpiarCampos();
           
        }

        private void CargarPerfiles()
        {
            try
            {
                using (OleDbConnection conexion =
                    conexionDB.ObtenerConexion())
                {
                    conexion.Open();

                    string sql =
                        "SELECT IdPerfil, Nombre FROM Perfil ORDER BY Nombre";

                    using (OleDbDataAdapter da =
                        new OleDbDataAdapter(sql, conexion))
                    {
                        DataTable tabla = new DataTable();

                        da.Fill(tabla);

                        cmbPerfil.DataSource = tabla;
                        cmbPerfil.DisplayMember = "Nombre";
                        cmbPerfil.ValueMember = "IdPerfil";
                        cmbPerfil.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

                    dgvUsuarios.DataSource = tabla;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
            {
                return;
            }


            {
                if (idUsuarioSeleccionado == 0)
                {
                    MessageBox.Show(
                        "Seleccione un usuario.");
                    return;
                }

                try
                {
                    using (OleDbConnection conexion =
                        conexionDB.ObtenerConexion())
                    {
                        conexion.Open();

                        string sql =
                            "UPDATE Usuario " +
                            "SET Nombre=?,Apellido=?,DNI=?,Usuario=?,Contrasenia=?,Perfil=?,Activo=? " +
                            "WHERE IdUsuario=?";

                        using (OleDbCommand cmd =
                            new OleDbCommand(sql, conexion))

                        {
                            int dni;

                            if (!int.TryParse(txtDNI.Text, out dni))
                            {
                                MessageBox.Show(
                                    "El DNI debe ser numérico.",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }
                            {
                                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                                cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                                cmd.Parameters.AddWithValue("@DNI", txtDNI.Text);
                                cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text);
                                cmd.Parameters.AddWithValue("@Contrasenia", txtContrasenia.Text);
                                cmd.Parameters.AddWithValue("@Perfil", cmbPerfil.Text);
                                cmd.Parameters.AddWithValue("@Activo", chkActivo.Checked);
                                cmd.Parameters.AddWithValue("@IdUsuario", idUsuarioSeleccionado);

                                cmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("Usuario modificado.");

                            CargarUsuarios();
                            LimpiarCampos();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }

            private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtDNI.Clear();
            txtUsuario.Clear();
            txtContrasenia.Clear();
            txtUsuario.Clear();

            cmbPerfil.SelectedIndex = -1;

            chkActivo.Checked = true;

            idUsuarioSeleccionado = 0;

            txtNombre.Focus();

            if (cmbSeleccionarUsuario.Items.Count > 0)
            {
                cmbSeleccionarUsuario.SelectedIndex = -1;
            }

            chkActivo.Checked = false;

            idUsuarioSeleccionado = 0;

            txtNombre.Focus();

        }



        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
{
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow fila =
                        dgvUsuarios.Rows[e.RowIndex];

                    idUsuarioSeleccionado =
                        Convert.ToInt32(fila.Cells["IdUsuario"].Value);

                    txtNombre.Text =
                        fila.Cells["Nombre"].Value.ToString();

                    txtApellido.Text =
                        fila.Cells["Apellido"].Value.ToString();

                    txtDNI.Text =
                        fila.Cells["DNI"].Value.ToString();

                    txtUsuario.Text =
                        fila.Cells["Usuario"].Value.ToString();

                    cmbPerfil.Text =
                        fila.Cells["Perfil"].Value.ToString();

                    chkActivo.Checked =
                        Convert.ToBoolean(fila.Cells["Activo"].Value);
                }


            }
        }
        

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
            {
                return;
            }
            try
            {
                using (OleDbConnection conexion =
                    conexionDB.ObtenerConexion())
                {
                    conexion.Open();

                    string sql =
                        "INSERT INTO Usuario " +
                        "(Nombre,Apellido,DNI,Usuario,Contrasenia,Perfil,Activo) " +
                        "VALUES (?,?,?,?,?,?,?)";

                    using (OleDbCommand cmd =
     new OleDbCommand(sql, conexion))
                    {
                        int dni;

                        if (!int.TryParse(txtDNI.Text, out dni))
                        {
                            MessageBox.Show(
                                "El DNI debe ser numérico.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                        {
                            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                            cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                            cmd.Parameters.AddWithValue("@DNI", txtDNI.Text);
                            cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text);
                            cmd.Parameters.AddWithValue("@Contrasenia", txtContrasenia.Text);
                            cmd.Parameters.AddWithValue("@Perfil", cmbPerfil.Text);
                            cmd.Parameters.AddWithValue("@Activo", chkActivo.Checked);

                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Usuario guardado.");

                        CargarUsuarios();
                        LimpiarCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool ValidarDatos()
        {
            StringBuilder errores = new StringBuilder();

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errores.AppendLine("- Debe ingresar el Nombre.");
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                errores.AppendLine("- Debe ingresar el Apellido.");
            }

            if (string.IsNullOrWhiteSpace(txtDNI.Text))
            {
                errores.AppendLine("- Debe ingresar el DNI.");
            }
            else
            {
                if (!long.TryParse(txtDNI.Text, out long dni))
                {
                    errores.AppendLine("- El DNI debe ser numérico.");
                }
                else if (txtDNI.Text.Length != 8)
                {
                    errores.AppendLine("- El DNI debe tener 8 caracteres.");
                }
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                errores.AppendLine("- Debe ingresar el Usuario.");
            }

            if (string.IsNullOrWhiteSpace(txtContrasenia.Text))
            {
                errores.AppendLine("- Debe ingresar la Contraseña.");
            }

            if (cmbPerfil.SelectedIndex == -1)
            {
                errores.AppendLine("- Debe seleccionar un Perfil.");
            }

            if (errores.Length > 0)
            {
                MessageBox.Show(
                    errores.ToString(),
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        private void btnEliminar_Click(object sender, EventArgs e)//Desactivar usuario
        {
            
{
                if (idUsuarioSeleccionado == 0)
                {
                    MessageBox.Show(
                        "Seleccione un usuario.");
                    return;
                }

                try
                {
                    using (OleDbConnection conexion =
                        conexionDB.ObtenerConexion())
                    {
                        conexion.Open();

                        string sql =
                            "UPDATE Usuario " +
                            "SET Activo = False " +
                            "WHERE IdUsuario = ?";

                        using (OleDbCommand cmd =
                            new OleDbCommand(sql, conexion))
                        {
                            cmd.Parameters.AddWithValue(
                                "@IdUsuario",
                                idUsuarioSeleccionado);

                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Usuario desactivado.");

                        CargarUsuarios();
                        LimpiarCampos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {

        }

        private void BtnConsultar_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void chkActivo_CheckedChanged(object sender, EventArgs e)
        {

        }
        /////
        private void cmbSeleccionarUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CargarComboUsuarios()
        {
            try
            {
                using (OleDbConnection conexion =
                    conexionDB.ObtenerConexion())
                {
                    conexion.Open();

                    string sql =
                        "SELECT IdUsuario, Usuario " +
                        "FROM Usuario " +
                        "ORDER BY Usuario";

                    DataTable tabla = new DataTable();

                    using (OleDbDataAdapter da =
                        new OleDbDataAdapter(sql, conexion))
                    {
                        da.Fill(tabla);
                    }

                    cmbSeleccionarUsuario.DataSource = tabla;
                    cmbSeleccionarUsuario.DisplayMember = "Usuario";
                    cmbSeleccionarUsuario.ValueMember = "IdUsuario";
                    cmbSeleccionarUsuario.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBuscarDatos_Click(object sender, EventArgs e)
        {
            if (cmbSeleccionarUsuario.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Seleccione un usuario.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (OleDbConnection conexion =
                    conexionDB.ObtenerConexion())
                {
                    conexion.Open();

                    string sql =
                        "SELECT * " +
                        "FROM Usuario " +
                        "WHERE IdUsuario = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue(
                            "@IdUsuario",
                            cmbSeleccionarUsuario.SelectedValue);

                        using (OleDbDataReader lector =
                            cmd.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                idUsuarioSeleccionado =
                                    Convert.ToInt32(
                                        lector["IdUsuario"]);

                                txtNombre.Text =
                                    lector["Nombre"].ToString();

                                txtApellido.Text =
                                    lector["Apellido"].ToString();

                                txtDNI.Text =
                                    lector["DNI"].ToString();

                                txtUsuario.Text =
                                    lector["Usuario"].ToString();

                                txtContrasenia.Text =
                                    lector["Contrasenia"].ToString();

                                cmbPerfil.Text =
                                    lector["Perfil"].ToString();

                                chkActivo.Checked =
                                    Convert.ToBoolean(
                                        lector["Activo"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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
    }
}
