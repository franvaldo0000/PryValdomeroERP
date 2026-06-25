
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Data.OleDb;
using System.Windows.Forms;
using System.IO;

namespace PryValdomeroERP
{
    public class clsConexionDB
    {

       
            private string cadenaConexion =
                @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\..\BaseDeDatos\ValdomeroERP.accdb;Persist Security Info=False;";

            public string EstadoConexion { get; private set; } = "Sin conexión";

            public OleDbConnection ObtenerConexion()
            {
                OleDbConnection conexion = new OleDbConnection(cadenaConexion);

                EstadoConexion = "Conexión creada";

                return conexion;
            }
        }
    }
    
   



    


