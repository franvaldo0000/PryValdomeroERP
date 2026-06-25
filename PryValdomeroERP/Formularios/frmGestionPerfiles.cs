using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PryValdomeroERP
{
    public partial class frmGestionPerfiles : Form
    {
        private string usuarioLogueado;

        public frmGestionPerfiles(string usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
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
