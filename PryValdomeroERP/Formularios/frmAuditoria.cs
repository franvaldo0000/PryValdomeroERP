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
    public partial class frmAuditoria : Form

    {
        private clsConexionDB conexionDB = new clsConexionDB();
        private clsAuditoria auditoria = new clsAuditoria();
        private string usuarioLogueado;


        public frmAuditoria(string usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
        }

        private void frmAuditoria_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
            CargarAcciones();
            CargarAuditoria();
        }

        private void CargarUsuarios()
        {
            try
            {
                using (OleDbConnection conexion = conexionDB.ObtenerConexion())
                {
                    conexion.Open();
                    string sql = "SELECT DISTINCT Usuario FROM [Auditoria-Movimientos] ORDER BY Usuario";
                    using (OleDbDataAdapter da = new OleDbDataAdapter(sql, conexion))
                    {
                        DataTable tabla = new DataTable();
                        da.Fill(tabla);
                        cmbUsuario.DataSource = tabla;
                        cmbUsuario.DisplayMember = "Usuario";
                        cmbUsuario.ValueMember = "Usuario";
                        cmbUsuario.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios: " + ex.Message);
            }
        }

        private void CargarAcciones()
        {
            // Cargar acciones disponibles
            cmbAccion.Items.Add("Todos");
            cmbAccion.Items.Add("Iniciar Sesión");
            cmbAccion.Items.Add("Cerrar Sesión");
            cmbAccion.Items.Add("Registrar Usuario");
            cmbAccion.Items.Add("Modificar Usuario");
            cmbAccion.Items.Add("Eliminar Usuario");
            cmbAccion.Items.Add("Acceder a Usuarios");
            cmbAccion.SelectedIndex = 0;
        }

        private void CargarAuditoria()
        {
            try
            {
                using (OleDbConnection conexion = conexionDB.ObtenerConexion())
                {
                    conexion.Open();
                    string sql = "SELECT * FROM [Auditoria-Movimientos] ORDER BY FechaHora DESC";
                    using (OleDbDataAdapter da = new OleDbDataAdapter(sql, conexion))
                    {
                        DataTable tabla = new DataTable();
                        da.Fill(tabla);
                        dgvDatos.DataSource = tabla;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar auditoría: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("SELECT * FROM [Auditoria-Movimientos] WHERE 1=1");

                // Filtro por usuario
                if (cmbUsuario.SelectedIndex != -1)
                {
                    sql.Append(" AND Usuario = ?");
                }

                // Filtro por acción
                if (cmbAccion.SelectedIndex > 0)
                {
                    sql.Append(" AND Accion = ?");
                }

                // Filtro por fecha
                if (chkFecha.Checked)
                {
                    sql.Append(" AND FechaHora >= ? AND FechaHora <= ?");
                }

                sql.Append(" ORDER BY FechaHora DESC");

                using (OleDbConnection conexion = conexionDB.ObtenerConexion())
                {
                    conexion.Open();
                    using (OleDbCommand cmd = new OleDbCommand(sql.ToString(), conexion))
                    {
                        int paramIndex = 1;
                        if (cmbUsuario.SelectedIndex != -1)
                        {
                            cmd.Parameters.AddWithValue("@p" + paramIndex++, cmbUsuario.SelectedValue);
                        }

                        if (cmbAccion.SelectedIndex > 0)
                        {
                            cmd.Parameters.AddWithValue("@p" + paramIndex++, cmbAccion.Text);
                        }

                        if (chkFecha.Checked)
                        {
                            cmd.Parameters.AddWithValue("@p" + paramIndex++, dtpDesde.Value);
                            cmd.Parameters.AddWithValue("@p" + paramIndex++, dtpHasta.Value);
                        }

                        using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                        {
                            DataTable tabla = new DataTable();
                            da.Fill(tabla);
                            dgvDatos.DataSource = tabla;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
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
