using System;
using System.Data.OleDb;

namespace PryValdomeroERP
{
    public class clsAuditoria
    {
        private clsConexionDB conexionDB = new clsConexionDB();

        public void RegistrarMovimiento(string usuario, string perfil, string accion, string formulario)
        {
            try
            {
                using (OleDbConnection conexion = conexionDB.ObtenerConexion())
                {
                    conexion.Open();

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
                // Log del error
                Console.WriteLine("Error en auditoría: " + ex.Message);
            }
        }

        public void RegistrarSesion(string usuario, string perfil, int intentos)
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
                Console.WriteLine("Error en auditoría de sesión: " + ex.Message);
            }
        }
    }
}