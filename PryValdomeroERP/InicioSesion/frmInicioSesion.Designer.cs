namespace PryValdomeroERP
{
    partial class frmInicioSesion
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInicioSesion));
            this.gpbIniciarSecion = new System.Windows.Forms.GroupBox();
            this.lblIngresarUsuario = new System.Windows.Forms.Label();
            this.chbVerContrasenia = new System.Windows.Forms.CheckBox();
            this.txtContrasenia = new System.Windows.Forms.TextBox();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblContrasenia = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.pbxFotoPerfil = new System.Windows.Forms.PictureBox();
            this.gpbIniciarSecion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFotoPerfil)).BeginInit();
            this.SuspendLayout();
            // 
            // gpbIniciarSecion
            // 
            this.gpbIniciarSecion.Controls.Add(this.lblIngresarUsuario);
            this.gpbIniciarSecion.Controls.Add(this.chbVerContrasenia);
            this.gpbIniciarSecion.Controls.Add(this.txtContrasenia);
            this.gpbIniciarSecion.Controls.Add(this.txtUsuario);
            this.gpbIniciarSecion.Controls.Add(this.lblUsuario);
            this.gpbIniciarSecion.Controls.Add(this.lblContrasenia);
            this.gpbIniciarSecion.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbIniciarSecion.Location = new System.Drawing.Point(49, 234);
            this.gpbIniciarSecion.Name = "gpbIniciarSecion";
            this.gpbIniciarSecion.Size = new System.Drawing.Size(403, 208);
            this.gpbIniciarSecion.TabIndex = 8;
            this.gpbIniciarSecion.TabStop = false;
            this.gpbIniciarSecion.Text = "Iniciar Sesión";
            // 
            // lblIngresarUsuario
            // 
            this.lblIngresarUsuario.AutoSize = true;
            this.lblIngresarUsuario.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIngresarUsuario.Location = new System.Drawing.Point(168, 88);
            this.lblIngresarUsuario.Name = "lblIngresarUsuario";
            this.lblIngresarUsuario.Size = new System.Drawing.Size(195, 19);
            this.lblIngresarUsuario.TabIndex = 11;
            this.lblIngresarUsuario.Text = "Ingrese su Nombre de Usuario";
            // 
            // chbVerContrasenia
            // 
            this.chbVerContrasenia.AutoSize = true;
            this.chbVerContrasenia.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chbVerContrasenia.Location = new System.Drawing.Point(245, 157);
            this.chbVerContrasenia.Name = "chbVerContrasenia";
            this.chbVerContrasenia.Size = new System.Drawing.Size(133, 23);
            this.chbVerContrasenia.TabIndex = 10;
            this.chbVerContrasenia.Text = "Ver Contraseña";
            this.chbVerContrasenia.UseVisualStyleBackColor = true;
            this.chbVerContrasenia.CheckedChanged += new System.EventHandler(this.chbVerContrasenia_CheckedChanged);
            // 
            // txtContrasenia
            // 
            this.txtContrasenia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContrasenia.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContrasenia.Location = new System.Drawing.Point(172, 125);
            this.txtContrasenia.Name = "txtContrasenia";
            this.txtContrasenia.Size = new System.Drawing.Size(183, 26);
            this.txtContrasenia.TabIndex = 7;
            // 
            // txtUsuario
            // 
            this.txtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsuario.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsuario.Location = new System.Drawing.Point(172, 50);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(183, 26);
            this.txtUsuario.TabIndex = 6;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.Location = new System.Drawing.Point(65, 54);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(79, 22);
            this.lblUsuario.TabIndex = 4;
            this.lblUsuario.Text = "Usuario:";
            // 
            // lblContrasenia
            // 
            this.lblContrasenia.AutoSize = true;
            this.lblContrasenia.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContrasenia.Location = new System.Drawing.Point(39, 129);
            this.lblContrasenia.Name = "lblContrasenia";
            this.lblContrasenia.Size = new System.Drawing.Size(110, 22);
            this.lblContrasenia.TabIndex = 5;
            this.lblContrasenia.Text = "Contraseña:";
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Red;
            this.btnSalir.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.Location = new System.Drawing.Point(109, 448);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(108, 46);
            this.btnSalir.TabIndex = 8;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnIngresar
            // 
            this.btnIngresar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnIngresar.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresar.Location = new System.Drawing.Point(273, 448);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(124, 46);
            this.btnIngresar.TabIndex = 3;
            this.btnIngresar.Text = "Ingresar";
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // pbxFotoPerfil
            // 
            this.pbxFotoPerfil.Image = global::PryValdomeroERP.Properties.Resources.LaFotoLogin1;
            this.pbxFotoPerfil.Location = new System.Drawing.Point(157, 22);
            this.pbxFotoPerfil.Name = "pbxFotoPerfil";
            this.pbxFotoPerfil.Size = new System.Drawing.Size(200, 197);
            this.pbxFotoPerfil.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxFotoPerfil.TabIndex = 9;
            this.pbxFotoPerfil.TabStop = false;
            // 
            // frmInicioSesion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(515, 533);
            this.Controls.Add(this.pbxFotoPerfil);
            this.Controls.Add(this.gpbIniciarSecion);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnIngresar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmInicioSesion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inicio de Sesión";
            this.Load += new System.EventHandler(this.frmInicioSesion_Load);
            this.gpbIniciarSecion.ResumeLayout(false);
            this.gpbIniciarSecion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFotoPerfil)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gpbIniciarSecion;
        private System.Windows.Forms.CheckBox chbVerContrasenia;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.TextBox txtContrasenia;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Label lblContrasenia;
        private System.Windows.Forms.Label lblIngresarUsuario;
        private System.Windows.Forms.PictureBox pbxFotoPerfil;
    }
}

