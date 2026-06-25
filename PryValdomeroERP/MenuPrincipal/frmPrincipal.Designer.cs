namespace PryValdomeroERP
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            this.pnlCuadro = new System.Windows.Forms.Panel();
            this.btnConsultarDatos = new System.Windows.Forms.Button();
            this.btnDatosUsuario = new System.Windows.Forms.Button();
            this.btnGestionPerfiles = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.btnVerAuditoria = new System.Windows.Forms.Button();
            this.lblBienvenido = new System.Windows.Forms.Label();
            this.lblPerfil = new System.Windows.Forms.Label();
            this.lblHora = new System.Windows.Forms.Label();
            this.lblEstadoConexion = new System.Windows.Forms.Label();
            this.tmrHora = new System.Windows.Forms.Timer(this.components);
            this.pbxFotoPerfil = new System.Windows.Forms.PictureBox();
            this.pnlCuadro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFotoPerfil)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCuadro
            // 
            this.pnlCuadro.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlCuadro.Controls.Add(this.btnConsultarDatos);
            this.pnlCuadro.Controls.Add(this.btnDatosUsuario);
            this.pnlCuadro.Controls.Add(this.btnGestionPerfiles);
            this.pnlCuadro.Controls.Add(this.pbxFotoPerfil);
            this.pnlCuadro.Controls.Add(this.btnCerrarSesion);
            this.pnlCuadro.Controls.Add(this.btnVerAuditoria);
            this.pnlCuadro.Location = new System.Drawing.Point(-15, -13);
            this.pnlCuadro.Name = "pnlCuadro";
            this.pnlCuadro.Size = new System.Drawing.Size(281, 604);
            this.pnlCuadro.TabIndex = 12;
            // 
            // btnConsultarDatos
            // 
            this.btnConsultarDatos.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultarDatos.Location = new System.Drawing.Point(46, 365);
            this.btnConsultarDatos.Name = "btnConsultarDatos";
            this.btnConsultarDatos.Size = new System.Drawing.Size(196, 41);
            this.btnConsultarDatos.TabIndex = 20;
            this.btnConsultarDatos.Text = "Consultar Datos";
            this.btnConsultarDatos.UseVisualStyleBackColor = true;
            this.btnConsultarDatos.Click += new System.EventHandler(this.btnConsultarDatos_Click);
            // 
            // btnDatosUsuario
            // 
            this.btnDatosUsuario.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDatosUsuario.Location = new System.Drawing.Point(46, 430);
            this.btnDatosUsuario.Name = "btnDatosUsuario";
            this.btnDatosUsuario.Size = new System.Drawing.Size(196, 42);
            this.btnDatosUsuario.TabIndex = 14;
            this.btnDatosUsuario.Text = "Datos Del Usuario";
            this.btnDatosUsuario.UseVisualStyleBackColor = true;
            this.btnDatosUsuario.Click += new System.EventHandler(this.btnDatosUsuario_Click);
            // 
            // btnGestionPerfiles
            // 
            this.btnGestionPerfiles.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGestionPerfiles.Location = new System.Drawing.Point(46, 241);
            this.btnGestionPerfiles.Name = "btnGestionPerfiles";
            this.btnGestionPerfiles.Size = new System.Drawing.Size(196, 37);
            this.btnGestionPerfiles.TabIndex = 13;
            this.btnGestionPerfiles.Text = "Gestion De Perfiles";
            this.btnGestionPerfiles.UseVisualStyleBackColor = true;
            this.btnGestionPerfiles.Click += new System.EventHandler(this.btnGestionPerfiles_Click);
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.BackColor = System.Drawing.Color.Red;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrarSesion.Location = new System.Drawing.Point(46, 498);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(196, 47);
            this.btnCerrarSesion.TabIndex = 10;
            this.btnCerrarSesion.Text = "Cerrar Sesión";
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);
            // 
            // btnVerAuditoria
            // 
            this.btnVerAuditoria.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerAuditoria.Location = new System.Drawing.Point(46, 300);
            this.btnVerAuditoria.Name = "btnVerAuditoria";
            this.btnVerAuditoria.Size = new System.Drawing.Size(196, 41);
            this.btnVerAuditoria.TabIndex = 11;
            this.btnVerAuditoria.Text = "Ver Auditoria";
            this.btnVerAuditoria.UseVisualStyleBackColor = true;
            this.btnVerAuditoria.Click += new System.EventHandler(this.btnVerAuditoria_Click);
            // 
            // lblBienvenido
            // 
            this.lblBienvenido.AutoSize = true;
            this.lblBienvenido.Font = new System.Drawing.Font("Cambria", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenido.Location = new System.Drawing.Point(292, 37);
            this.lblBienvenido.Name = "lblBienvenido";
            this.lblBienvenido.Size = new System.Drawing.Size(159, 32);
            this.lblBienvenido.TabIndex = 13;
            this.lblBienvenido.Text = "Bienvenido:";
            // 
            // lblPerfil
            // 
            this.lblPerfil.AutoSize = true;
            this.lblPerfil.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPerfil.Location = new System.Drawing.Point(622, 468);
            this.lblPerfil.Name = "lblPerfil";
            this.lblPerfil.Size = new System.Drawing.Size(64, 22);
            this.lblPerfil.TabIndex = 14;
            this.lblPerfil.Text = "Perfil:";
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.Location = new System.Drawing.Point(622, 519);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(52, 22);
            this.lblHora.TabIndex = 15;
            this.lblHora.Text = "Hora";
            this.lblHora.Click += new System.EventHandler(this.lblHora_Click);
            // 
            // lblEstadoConexion
            // 
            this.lblEstadoConexion.AutoSize = true;
            this.lblEstadoConexion.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoConexion.Location = new System.Drawing.Point(283, 519);
            this.lblEstadoConexion.Name = "lblEstadoConexion";
            this.lblEstadoConexion.Size = new System.Drawing.Size(142, 19);
            this.lblEstadoConexion.TabIndex = 17;
            this.lblEstadoConexion.Text = "Estado de Conexion";
            // 
            // tmrHora
            // 
            this.tmrHora.Enabled = true;
            this.tmrHora.Interval = 1000;
            this.tmrHora.Tick += new System.EventHandler(this.tmrHora_Tick);
            // 
            // pbxFotoPerfil
            // 
            this.pbxFotoPerfil.Image = global::PryValdomeroERP.Properties.Resources.Captura_de_pantalla_2026_06_02_003343;
            this.pbxFotoPerfil.Location = new System.Drawing.Point(15, 14);
            this.pbxFotoPerfil.Name = "pbxFotoPerfil";
            this.pbxFotoPerfil.Size = new System.Drawing.Size(266, 200);
            this.pbxFotoPerfil.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxFotoPerfil.TabIndex = 12;
            this.pbxFotoPerfil.TabStop = false;
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(823, 554);
            this.Controls.Add(this.lblEstadoConexion);
            this.Controls.Add(this.lblHora);
            this.Controls.Add(this.lblPerfil);
            this.Controls.Add(this.lblBienvenido);
            this.Controls.Add(this.pnlCuadro);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Principal";
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            this.pnlCuadro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbxFotoPerfil)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlCuadro;
        private System.Windows.Forms.PictureBox pbxFotoPerfil;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Button btnVerAuditoria;
        private System.Windows.Forms.Label lblBienvenido;
        private System.Windows.Forms.Label lblPerfil;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Button btnGestionPerfiles;
        private System.Windows.Forms.Button btnDatosUsuario;
        private System.Windows.Forms.Label lblEstadoConexion;
        private System.Windows.Forms.Timer tmrHora;
        private System.Windows.Forms.Button btnConsultarDatos;
    }
}