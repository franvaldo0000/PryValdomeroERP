namespace PryValdomeroERP
{
    partial class frmUsuario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUsuario));
            this.gpbDatosPersonales = new System.Windows.Forms.GroupBox();
            this.cmbPerfil = new System.Windows.Forms.ComboBox();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.lblPerfil = new System.Windows.Forms.Label();
            this.txtContrasenia = new System.Windows.Forms.TextBox();
            this.lblContrasenia = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtDNI = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblDNI = new System.Windows.Forms.Label();
            this.btnAgregarContacto = new System.Windows.Forms.Button();
            this.cmbTipoContacto = new System.Windows.Forms.ComboBox();
            this.cmbSeleccionarContacto = new System.Windows.Forms.ComboBox();
            this.lblSeleccionarContacto = new System.Windows.Forms.Label();
            this.lblTipoContacto = new System.Windows.Forms.Label();
            this.lblMail = new System.Windows.Forms.Label();
            this.txtUsuarioRedSocial = new System.Windows.Forms.TextBox();
            this.txtMail = new System.Windows.Forms.TextBox();
            this.lblRedSocial = new System.Windows.Forms.Label();
            this.lblUsuarioRedSocial = new System.Windows.Forms.Label();
            this.cmbRedSocial = new System.Windows.Forms.ComboBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.btnAgregarDomicilio = new System.Windows.Forms.Button();
            this.cmbSelecionarDomicilio = new System.Windows.Forms.ComboBox();
            this.lblSeleccionarDomicilio = new System.Windows.Forms.Label();
            this.cmbTipoDomicilio = new System.Windows.Forms.ComboBox();
            this.lblProvincia = new System.Windows.Forms.Label();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.lblTipoDomicilio = new System.Windows.Forms.Label();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.lblLocalidad = new System.Windows.Forms.Label();
            this.chkResidencia = new System.Windows.Forms.CheckBox();
            this.cmbLocalidad = new System.Windows.Forms.ComboBox();
            this.cmbProvincia = new System.Windows.Forms.ComboBox();
            this.txtGeolocalizacion = new System.Windows.Forms.TextBox();
            this.lblGeolocalizacion = new System.Windows.Forms.Label();
            this.gpbSeleccionarUsuario = new System.Windows.Forms.GroupBox();
            this.cmbUsuario = new System.Windows.Forms.ComboBox();
            this.btnBuscarDatos = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.lblEstadoConexion = new System.Windows.Forms.Label();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnGuardarCambios = new System.Windows.Forms.Button();
            this.btnDarDeBaja = new System.Windows.Forms.Button();
            this.lblReloj = new System.Windows.Forms.Label();
            this.tcDatosAdicionales = new System.Windows.Forms.TabControl();
            this.tpDomicilio = new System.Windows.Forms.TabPage();
            this.btnEliminarDomicilio = new System.Windows.Forms.Button();
            this.btnGuardarDomicilio = new System.Windows.Forms.Button();
            this.tpContacto = new System.Windows.Forms.TabPage();
            this.btnEliminarContacto = new System.Windows.Forms.Button();
            this.btnGuardarContacto = new System.Windows.Forms.Button();
            this.tmrHora = new System.Windows.Forms.Timer(this.components);
            this.gpbDatosPersonales.SuspendLayout();
            this.gpbSeleccionarUsuario.SuspendLayout();
            this.tcDatosAdicionales.SuspendLayout();
            this.tpDomicilio.SuspendLayout();
            this.tpContacto.SuspendLayout();
            this.SuspendLayout();
            // 
            // gpbDatosPersonales
            // 
            this.gpbDatosPersonales.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.gpbDatosPersonales.Controls.Add(this.cmbPerfil);
            this.gpbDatosPersonales.Controls.Add(this.chkActivo);
            this.gpbDatosPersonales.Controls.Add(this.lblPerfil);
            this.gpbDatosPersonales.Controls.Add(this.txtContrasenia);
            this.gpbDatosPersonales.Controls.Add(this.lblContrasenia);
            this.gpbDatosPersonales.Controls.Add(this.txtUsuario);
            this.gpbDatosPersonales.Controls.Add(this.lblUsuario);
            this.gpbDatosPersonales.Controls.Add(this.txtNombre);
            this.gpbDatosPersonales.Controls.Add(this.txtApellido);
            this.gpbDatosPersonales.Controls.Add(this.txtDNI);
            this.gpbDatosPersonales.Controls.Add(this.lblNombre);
            this.gpbDatosPersonales.Controls.Add(this.lblApellido);
            this.gpbDatosPersonales.Controls.Add(this.lblDNI);
            this.gpbDatosPersonales.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbDatosPersonales.Location = new System.Drawing.Point(21, 85);
            this.gpbDatosPersonales.Name = "gpbDatosPersonales";
            this.gpbDatosPersonales.Size = new System.Drawing.Size(921, 138);
            this.gpbDatosPersonales.TabIndex = 1;
            this.gpbDatosPersonales.TabStop = false;
            this.gpbDatosPersonales.Text = "Datos Personales";
            this.gpbDatosPersonales.Enter += new System.EventHandler(this.gpbDatosPersonales_Enter);
            // 
            // cmbPerfil
            // 
            this.cmbPerfil.FormattingEnabled = true;
            this.cmbPerfil.Items.AddRange(new object[] {
            "admin",
            "usuario",
            "Recursos Humanos"});
            this.cmbPerfil.Location = new System.Drawing.Point(713, 70);
            this.cmbPerfil.Name = "cmbPerfil";
            this.cmbPerfil.Size = new System.Drawing.Size(172, 27);
            this.cmbPerfil.TabIndex = 6;
            this.cmbPerfil.SelectedIndexChanged += new System.EventHandler(this.cmbPerfil_SelectedIndexChanged);
            // 
            // chkActivo
            // 
            this.chkActivo.AutoSize = true;
            this.chkActivo.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkActivo.Location = new System.Drawing.Point(701, 103);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(161, 28);
            this.chkActivo.TabIndex = 3;
            this.chkActivo.Text = "Usuario Activo";
            this.chkActivo.UseVisualStyleBackColor = true;
            // 
            // lblPerfil
            // 
            this.lblPerfil.AutoSize = true;
            this.lblPerfil.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPerfil.Location = new System.Drawing.Point(647, 75);
            this.lblPerfil.Name = "lblPerfil";
            this.lblPerfil.Size = new System.Drawing.Size(60, 22);
            this.lblPerfil.TabIndex = 6;
            this.lblPerfil.Text = "Perfil:";
            // 
            // txtContrasenia
            // 
            this.txtContrasenia.Location = new System.Drawing.Point(135, 71);
            this.txtContrasenia.Name = "txtContrasenia";
            this.txtContrasenia.Size = new System.Drawing.Size(187, 26);
            this.txtContrasenia.TabIndex = 5;
            // 
            // lblContrasenia
            // 
            this.lblContrasenia.AutoSize = true;
            this.lblContrasenia.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContrasenia.Location = new System.Drawing.Point(19, 75);
            this.lblContrasenia.Name = "lblContrasenia";
            this.lblContrasenia.Size = new System.Drawing.Size(110, 22);
            this.lblContrasenia.TabIndex = 5;
            this.lblContrasenia.Text = "Contraseña:";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(138, 25);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(187, 26);
            this.txtUsuario.TabIndex = 4;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuario.Location = new System.Drawing.Point(30, 30);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(79, 22);
            this.lblUsuario.TabIndex = 4;
            this.lblUsuario.Text = "Usuario:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(440, 26);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(175, 26);
            this.txtNombre.TabIndex = 1;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(440, 71);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(177, 26);
            this.txtApellido.TabIndex = 2;
            // 
            // txtDNI
            // 
            this.txtDNI.Location = new System.Drawing.Point(714, 25);
            this.txtDNI.Name = "txtDNI";
            this.txtDNI.Size = new System.Drawing.Size(171, 26);
            this.txtDNI.TabIndex = 3;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(352, 32);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(81, 22);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApellido.Location = new System.Drawing.Point(352, 75);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(82, 22);
            this.lblApellido.TabIndex = 2;
            this.lblApellido.Text = "Apellido:";
            // 
            // lblDNI
            // 
            this.lblDNI.AutoSize = true;
            this.lblDNI.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDNI.Location = new System.Drawing.Point(657, 29);
            this.lblDNI.Name = "lblDNI";
            this.lblDNI.Size = new System.Drawing.Size(50, 22);
            this.lblDNI.TabIndex = 3;
            this.lblDNI.Text = "DNI:";
            // 
            // btnAgregarContacto
            // 
            this.btnAgregarContacto.BackColor = System.Drawing.Color.Lime;
            this.btnAgregarContacto.Location = new System.Drawing.Point(657, 233);
            this.btnAgregarContacto.Name = "btnAgregarContacto";
            this.btnAgregarContacto.Size = new System.Drawing.Size(198, 42);
            this.btnAgregarContacto.TabIndex = 12;
            this.btnAgregarContacto.Text = "Agregar Contacto";
            this.btnAgregarContacto.UseVisualStyleBackColor = false;
            // 
            // cmbTipoContacto
            // 
            this.cmbTipoContacto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoContacto.FormattingEnabled = true;
            this.cmbTipoContacto.Location = new System.Drawing.Point(205, 75);
            this.cmbTipoContacto.Name = "cmbTipoContacto";
            this.cmbTipoContacto.Size = new System.Drawing.Size(175, 32);
            this.cmbTipoContacto.TabIndex = 24;
            // 
            // cmbSeleccionarContacto
            // 
            this.cmbSeleccionarContacto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeleccionarContacto.FormattingEnabled = true;
            this.cmbSeleccionarContacto.Location = new System.Drawing.Point(205, 29);
            this.cmbSeleccionarContacto.Name = "cmbSeleccionarContacto";
            this.cmbSeleccionarContacto.Size = new System.Drawing.Size(175, 32);
            this.cmbSeleccionarContacto.TabIndex = 26;
            // 
            // lblSeleccionarContacto
            // 
            this.lblSeleccionarContacto.AutoSize = true;
            this.lblSeleccionarContacto.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeleccionarContacto.Location = new System.Drawing.Point(26, 36);
            this.lblSeleccionarContacto.Name = "lblSeleccionarContacto";
            this.lblSeleccionarContacto.Size = new System.Drawing.Size(148, 19);
            this.lblSeleccionarContacto.TabIndex = 27;
            this.lblSeleccionarContacto.Text = "Selecionar Contacto:";
            // 
            // lblTipoContacto
            // 
            this.lblTipoContacto.AutoSize = true;
            this.lblTipoContacto.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoContacto.Location = new System.Drawing.Point(70, 82);
            this.lblTipoContacto.Name = "lblTipoContacto";
            this.lblTipoContacto.Size = new System.Drawing.Size(104, 19);
            this.lblTipoContacto.TabIndex = 25;
            this.lblTipoContacto.Text = "Tipo contacto:";
            // 
            // lblMail
            // 
            this.lblMail.AutoSize = true;
            this.lblMail.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMail.Location = new System.Drawing.Point(529, 42);
            this.lblMail.Name = "lblMail";
            this.lblMail.Size = new System.Drawing.Size(46, 19);
            this.lblMail.TabIndex = 17;
            this.lblMail.Text = "Mail:";
            this.lblMail.Click += new System.EventHandler(this.lblMail_Click);
            // 
            // txtUsuarioRedSocial
            // 
            this.txtUsuarioRedSocial.Location = new System.Drawing.Point(612, 85);
            this.txtUsuarioRedSocial.Name = "txtUsuarioRedSocial";
            this.txtUsuarioRedSocial.Size = new System.Drawing.Size(175, 32);
            this.txtUsuarioRedSocial.TabIndex = 21;
            // 
            // txtMail
            // 
            this.txtMail.Location = new System.Drawing.Point(612, 35);
            this.txtMail.Name = "txtMail";
            this.txtMail.Size = new System.Drawing.Size(175, 32);
            this.txtMail.TabIndex = 16;
            this.txtMail.TextChanged += new System.EventHandler(this.txtMail_TextChanged);
            // 
            // lblRedSocial
            // 
            this.lblRedSocial.AutoSize = true;
            this.lblRedSocial.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRedSocial.Location = new System.Drawing.Point(497, 147);
            this.lblRedSocial.Name = "lblRedSocial";
            this.lblRedSocial.Size = new System.Drawing.Size(86, 19);
            this.lblRedSocial.TabIndex = 20;
            this.lblRedSocial.Text = "Red Social:";
            this.lblRedSocial.Click += new System.EventHandler(this.lblRedSocial_Click);
            // 
            // lblUsuarioRedSocial
            // 
            this.lblUsuarioRedSocial.AutoSize = true;
            this.lblUsuarioRedSocial.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarioRedSocial.Location = new System.Drawing.Point(449, 98);
            this.lblUsuarioRedSocial.Name = "lblUsuarioRedSocial";
            this.lblUsuarioRedSocial.Size = new System.Drawing.Size(134, 19);
            this.lblUsuarioRedSocial.TabIndex = 23;
            this.lblUsuarioRedSocial.Text = "Usuario red social:";
            // 
            // cmbRedSocial
            // 
            this.cmbRedSocial.FormattingEnabled = true;
            this.cmbRedSocial.Items.AddRange(new object[] {
            "Instagram",
            "Twiter",
            "Facebook"});
            this.cmbRedSocial.Location = new System.Drawing.Point(612, 140);
            this.cmbRedSocial.Name = "cmbRedSocial";
            this.cmbRedSocial.Size = new System.Drawing.Size(175, 32);
            this.cmbRedSocial.TabIndex = 19;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelefono.Location = new System.Drawing.Point(102, 137);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(72, 19);
            this.lblTelefono.TabIndex = 22;
            this.lblTelefono.Text = "Teléfono:";
            this.lblTelefono.Click += new System.EventHandler(this.lblTelefono_Click);
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(205, 124);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(174, 32);
            this.txtTelefono.TabIndex = 18;
            this.txtTelefono.TextChanged += new System.EventHandler(this.txtTelefono_TextChanged);
            // 
            // btnAgregarDomicilio
            // 
            this.btnAgregarDomicilio.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarDomicilio.Location = new System.Drawing.Point(684, 243);
            this.btnAgregarDomicilio.Name = "btnAgregarDomicilio";
            this.btnAgregarDomicilio.Size = new System.Drawing.Size(156, 38);
            this.btnAgregarDomicilio.TabIndex = 40;
            this.btnAgregarDomicilio.Text = "Agregar Domicilio";
            this.btnAgregarDomicilio.UseVisualStyleBackColor = true;
            this.btnAgregarDomicilio.Click += new System.EventHandler(this.btnAgregarDomicilio_Click);
            // 
            // cmbSelecionarDomicilio
            // 
            this.cmbSelecionarDomicilio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSelecionarDomicilio.FormattingEnabled = true;
            this.cmbSelecionarDomicilio.Location = new System.Drawing.Point(214, 34);
            this.cmbSelecionarDomicilio.Name = "cmbSelecionarDomicilio";
            this.cmbSelecionarDomicilio.Size = new System.Drawing.Size(177, 32);
            this.cmbSelecionarDomicilio.TabIndex = 38;
            // 
            // lblSeleccionarDomicilio
            // 
            this.lblSeleccionarDomicilio.AutoSize = true;
            this.lblSeleccionarDomicilio.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeleccionarDomicilio.Location = new System.Drawing.Point(16, 34);
            this.lblSeleccionarDomicilio.Name = "lblSeleccionarDomicilio";
            this.lblSeleccionarDomicilio.Size = new System.Drawing.Size(184, 22);
            this.lblSeleccionarDomicilio.TabIndex = 39;
            this.lblSeleccionarDomicilio.Text = "Selecionar Domicilio:";
            // 
            // cmbTipoDomicilio
            // 
            this.cmbTipoDomicilio.FormattingEnabled = true;
            this.cmbTipoDomicilio.Location = new System.Drawing.Point(214, 83);
            this.cmbTipoDomicilio.Name = "cmbTipoDomicilio";
            this.cmbTipoDomicilio.Size = new System.Drawing.Size(177, 32);
            this.cmbTipoDomicilio.TabIndex = 36;
            // 
            // lblProvincia
            // 
            this.lblProvincia.AutoSize = true;
            this.lblProvincia.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProvincia.Location = new System.Drawing.Point(577, 54);
            this.lblProvincia.Name = "lblProvincia";
            this.lblProvincia.Size = new System.Drawing.Size(93, 22);
            this.lblProvincia.TabIndex = 30;
            this.lblProvincia.Text = "Provincia:";
            this.lblProvincia.Click += new System.EventHandler(this.lblProvincia_Click);
            // 
            // lblDireccion
            // 
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDireccion.Location = new System.Drawing.Point(104, 145);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(94, 22);
            this.lblDireccion.TabIndex = 28;
            this.lblDireccion.Text = "Dirección:";
            // 
            // lblTipoDomicilio
            // 
            this.lblTipoDomicilio.AutoSize = true;
            this.lblTipoDomicilio.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoDomicilio.Location = new System.Drawing.Point(38, 88);
            this.lblTipoDomicilio.Name = "lblTipoDomicilio";
            this.lblTipoDomicilio.Size = new System.Drawing.Size(160, 22);
            this.lblTipoDomicilio.TabIndex = 37;
            this.lblTipoDomicilio.Text = "Tipo de Domicilio:";
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(214, 135);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(177, 32);
            this.txtDireccion.TabIndex = 27;
            // 
            // lblLocalidad
            // 
            this.lblLocalidad.AutoSize = true;
            this.lblLocalidad.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocalidad.Location = new System.Drawing.Point(579, 112);
            this.lblLocalidad.Name = "lblLocalidad";
            this.lblLocalidad.Size = new System.Drawing.Size(96, 22);
            this.lblLocalidad.TabIndex = 32;
            this.lblLocalidad.Text = "Localidad:";
            // 
            // chkResidencia
            // 
            this.chkResidencia.AutoSize = true;
            this.chkResidencia.Location = new System.Drawing.Point(213, 190);
            this.chkResidencia.Name = "chkResidencia";
            this.chkResidencia.Size = new System.Drawing.Size(206, 28);
            this.chkResidencia.TabIndex = 35;
            this.chkResidencia.Text = "Reside Actualmente";
            this.chkResidencia.UseVisualStyleBackColor = true;
            // 
            // cmbLocalidad
            // 
            this.cmbLocalidad.FormattingEnabled = true;
            this.cmbLocalidad.Location = new System.Drawing.Point(681, 102);
            this.cmbLocalidad.Name = "cmbLocalidad";
            this.cmbLocalidad.Size = new System.Drawing.Size(157, 32);
            this.cmbLocalidad.TabIndex = 31;
            // 
            // cmbProvincia
            // 
            this.cmbProvincia.FormattingEnabled = true;
            this.cmbProvincia.Items.AddRange(new object[] {
            "Buenos Aires",
            "Catamarca",
            "Chaco",
            "Chubut",
            "Córdoba",
            "Corrientes",
            "Entre Ríos",
            "Formosa",
            "Jujuy",
            "La Pampa",
            "La Rioja",
            "Mendoza",
            "Misiones",
            "Neuquén",
            "Río Negro",
            "Salta",
            "San Juan",
            "San Luis",
            "Santa Cruz",
            "Santa Fe",
            "Santiago del Estero",
            "Tierra del Fuego",
            "Tucumán"});
            this.cmbProvincia.Location = new System.Drawing.Point(676, 44);
            this.cmbProvincia.Name = "cmbProvincia";
            this.cmbProvincia.Size = new System.Drawing.Size(162, 32);
            this.cmbProvincia.TabIndex = 29;
            // 
            // txtGeolocalizacion
            // 
            this.txtGeolocalizacion.Location = new System.Drawing.Point(682, 155);
            this.txtGeolocalizacion.Name = "txtGeolocalizacion";
            this.txtGeolocalizacion.Size = new System.Drawing.Size(157, 32);
            this.txtGeolocalizacion.TabIndex = 33;
            // 
            // lblGeolocalizacion
            // 
            this.lblGeolocalizacion.AutoSize = true;
            this.lblGeolocalizacion.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGeolocalizacion.Location = new System.Drawing.Point(531, 165);
            this.lblGeolocalizacion.Name = "lblGeolocalizacion";
            this.lblGeolocalizacion.Size = new System.Drawing.Size(145, 22);
            this.lblGeolocalizacion.TabIndex = 34;
            this.lblGeolocalizacion.Text = "Geolocalizacion:";
            // 
            // gpbSeleccionarUsuario
            // 
            this.gpbSeleccionarUsuario.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.gpbSeleccionarUsuario.Controls.Add(this.cmbUsuario);
            this.gpbSeleccionarUsuario.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpbSeleccionarUsuario.Location = new System.Drawing.Point(21, 12);
            this.gpbSeleccionarUsuario.Name = "gpbSeleccionarUsuario";
            this.gpbSeleccionarUsuario.Size = new System.Drawing.Size(393, 57);
            this.gpbSeleccionarUsuario.TabIndex = 5;
            this.gpbSeleccionarUsuario.TabStop = false;
            this.gpbSeleccionarUsuario.Text = "Selecione el Usuario ";
            // 
            // cmbUsuario
            // 
            this.cmbUsuario.FormattingEnabled = true;
            this.cmbUsuario.Location = new System.Drawing.Point(23, 19);
            this.cmbUsuario.Name = "cmbUsuario";
            this.cmbUsuario.Size = new System.Drawing.Size(351, 27);
            this.cmbUsuario.TabIndex = 0;
            this.cmbUsuario.SelectedIndexChanged += new System.EventHandler(this.cmbUsuario_SelectedIndexChanged);
            // 
            // btnBuscarDatos
            // 
            this.btnBuscarDatos.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarDatos.Location = new System.Drawing.Point(434, 23);
            this.btnBuscarDatos.Name = "btnBuscarDatos";
            this.btnBuscarDatos.Size = new System.Drawing.Size(160, 40);
            this.btnBuscarDatos.TabIndex = 1;
            this.btnBuscarDatos.Text = "Buscar Datos";
            this.btnBuscarDatos.UseVisualStyleBackColor = true;
            this.btnBuscarDatos.Click += new System.EventHandler(this.btnBuscarDatos_Click);
            // 
            // btnVolver
            // 
            this.btnVolver.BackColor = System.Drawing.Color.Red;
            this.btnVolver.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolver.Location = new System.Drawing.Point(797, 600);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(107, 38);
            this.btnVolver.TabIndex = 7;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = false;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // lblEstadoConexion
            // 
            this.lblEstadoConexion.AutoSize = true;
            this.lblEstadoConexion.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoConexion.Location = new System.Drawing.Point(41, 673);
            this.lblEstadoConexion.Name = "lblEstadoConexion";
            this.lblEstadoConexion.Size = new System.Drawing.Size(142, 19);
            this.lblEstadoConexion.TabIndex = 10;
            this.lblEstadoConexion.Text = "Estado de Conexion";
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.Lime;
            this.btnRegistrar.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.Location = new System.Drawing.Point(434, 601);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(119, 38);
            this.btnRegistrar.TabIndex = 11;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnGuardarCambios
            // 
            this.btnGuardarCambios.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarCambios.Location = new System.Drawing.Point(568, 601);
            this.btnGuardarCambios.Name = "btnGuardarCambios";
            this.btnGuardarCambios.Size = new System.Drawing.Size(200, 38);
            this.btnGuardarCambios.TabIndex = 6;
            this.btnGuardarCambios.Text = "Guardar Cambios";
            this.btnGuardarCambios.UseVisualStyleBackColor = true;
            this.btnGuardarCambios.Click += new System.EventHandler(this.btnGuardarCambios_Click);
            // 
            // btnDarDeBaja
            // 
            this.btnDarDeBaja.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDarDeBaja.Location = new System.Drawing.Point(618, 23);
            this.btnDarDeBaja.Name = "btnDarDeBaja";
            this.btnDarDeBaja.Size = new System.Drawing.Size(160, 40);
            this.btnDarDeBaja.TabIndex = 3;
            this.btnDarDeBaja.Text = "Dar de baja";
            this.btnDarDeBaja.UseVisualStyleBackColor = true;
            this.btnDarDeBaja.Click += new System.EventHandler(this.btnDarDeBaja_Click);
            // 
            // lblReloj
            // 
            this.lblReloj.AutoSize = true;
            this.lblReloj.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReloj.Location = new System.Drawing.Point(732, 682);
            this.lblReloj.Name = "lblReloj";
            this.lblReloj.Size = new System.Drawing.Size(54, 22);
            this.lblReloj.TabIndex = 16;
            this.lblReloj.Text = "Reloj";
            // 
            // tcDatosAdicionales
            // 
            this.tcDatosAdicionales.Controls.Add(this.tpDomicilio);
            this.tcDatosAdicionales.Controls.Add(this.tpContacto);
            this.tcDatosAdicionales.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tcDatosAdicionales.Location = new System.Drawing.Point(31, 229);
            this.tcDatosAdicionales.Multiline = true;
            this.tcDatosAdicionales.Name = "tcDatosAdicionales";
            this.tcDatosAdicionales.SelectedIndex = 0;
            this.tcDatosAdicionales.Size = new System.Drawing.Size(911, 344);
            this.tcDatosAdicionales.TabIndex = 23;
            // 
            // tpDomicilio
            // 
            this.tpDomicilio.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.tpDomicilio.Controls.Add(this.btnEliminarDomicilio);
            this.tpDomicilio.Controls.Add(this.btnGuardarDomicilio);
            this.tpDomicilio.Controls.Add(this.btnAgregarDomicilio);
            this.tpDomicilio.Controls.Add(this.cmbTipoDomicilio);
            this.tpDomicilio.Controls.Add(this.cmbSelecionarDomicilio);
            this.tpDomicilio.Controls.Add(this.lblGeolocalizacion);
            this.tpDomicilio.Controls.Add(this.lblSeleccionarDomicilio);
            this.tpDomicilio.Controls.Add(this.txtGeolocalizacion);
            this.tpDomicilio.Controls.Add(this.cmbProvincia);
            this.tpDomicilio.Controls.Add(this.lblProvincia);
            this.tpDomicilio.Controls.Add(this.cmbLocalidad);
            this.tpDomicilio.Controls.Add(this.lblDireccion);
            this.tpDomicilio.Controls.Add(this.chkResidencia);
            this.tpDomicilio.Controls.Add(this.lblTipoDomicilio);
            this.tpDomicilio.Controls.Add(this.lblLocalidad);
            this.tpDomicilio.Controls.Add(this.txtDireccion);
            this.tpDomicilio.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tpDomicilio.Location = new System.Drawing.Point(4, 33);
            this.tpDomicilio.Name = "tpDomicilio";
            this.tpDomicilio.Padding = new System.Windows.Forms.Padding(3);
            this.tpDomicilio.Size = new System.Drawing.Size(903, 307);
            this.tpDomicilio.TabIndex = 0;
            this.tpDomicilio.Text = "Domicilio";
            this.tpDomicilio.Click += new System.EventHandler(this.tpDomicilio_Click);
            // 
            // btnEliminarDomicilio
            // 
            this.btnEliminarDomicilio.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarDomicilio.Location = new System.Drawing.Point(287, 243);
            this.btnEliminarDomicilio.Name = "btnEliminarDomicilio";
            this.btnEliminarDomicilio.Size = new System.Drawing.Size(181, 38);
            this.btnEliminarDomicilio.TabIndex = 42;
            this.btnEliminarDomicilio.Text = "Eliminar Domicilio";
            this.btnEliminarDomicilio.UseVisualStyleBackColor = true;
            this.btnEliminarDomicilio.Click += new System.EventHandler(this.btnEliminarDomicilio_Click);
            // 
            // btnGuardarDomicilio
            // 
            this.btnGuardarDomicilio.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarDomicilio.Location = new System.Drawing.Point(486, 243);
            this.btnGuardarDomicilio.Name = "btnGuardarDomicilio";
            this.btnGuardarDomicilio.Size = new System.Drawing.Size(174, 38);
            this.btnGuardarDomicilio.TabIndex = 41;
            this.btnGuardarDomicilio.Text = "Guardar Cambios";
            this.btnGuardarDomicilio.UseVisualStyleBackColor = true;
            this.btnGuardarDomicilio.Click += new System.EventHandler(this.btnGuardarDomicilio_Click);
            // 
            // tpContacto
            // 
            this.tpContacto.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.tpContacto.Controls.Add(this.btnEliminarContacto);
            this.tpContacto.Controls.Add(this.btnGuardarContacto);
            this.tpContacto.Controls.Add(this.btnAgregarContacto);
            this.tpContacto.Controls.Add(this.lblMail);
            this.tpContacto.Controls.Add(this.cmbTipoContacto);
            this.tpContacto.Controls.Add(this.cmbRedSocial);
            this.tpContacto.Controls.Add(this.cmbSeleccionarContacto);
            this.tpContacto.Controls.Add(this.txtTelefono);
            this.tpContacto.Controls.Add(this.lblSeleccionarContacto);
            this.tpContacto.Controls.Add(this.lblTelefono);
            this.tpContacto.Controls.Add(this.lblTipoContacto);
            this.tpContacto.Controls.Add(this.lblUsuarioRedSocial);
            this.tpContacto.Controls.Add(this.lblRedSocial);
            this.tpContacto.Controls.Add(this.txtUsuarioRedSocial);
            this.tpContacto.Controls.Add(this.txtMail);
            this.tpContacto.Location = new System.Drawing.Point(4, 33);
            this.tpContacto.Name = "tpContacto";
            this.tpContacto.Padding = new System.Windows.Forms.Padding(3);
            this.tpContacto.Size = new System.Drawing.Size(903, 307);
            this.tpContacto.TabIndex = 1;
            this.tpContacto.Text = "Contacto";
            // 
            // btnEliminarContacto
            // 
            this.btnEliminarContacto.BackColor = System.Drawing.Color.Red;
            this.btnEliminarContacto.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarContacto.Location = new System.Drawing.Point(220, 233);
            this.btnEliminarContacto.Name = "btnEliminarContacto";
            this.btnEliminarContacto.Size = new System.Drawing.Size(200, 38);
            this.btnEliminarContacto.TabIndex = 29;
            this.btnEliminarContacto.Text = "Eliminar Contacto";
            this.btnEliminarContacto.UseVisualStyleBackColor = false;
            // 
            // btnGuardarContacto
            // 
            this.btnGuardarContacto.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarContacto.Location = new System.Drawing.Point(437, 233);
            this.btnGuardarContacto.Name = "btnGuardarContacto";
            this.btnGuardarContacto.Size = new System.Drawing.Size(200, 38);
            this.btnGuardarContacto.TabIndex = 28;
            this.btnGuardarContacto.Text = "Guardar Cambios";
            this.btnGuardarContacto.UseVisualStyleBackColor = true;
            // 
            // tmrHora
            // 
            this.tmrHora.Tick += new System.EventHandler(this.tmrHora_Tick);
            // 
            // frmUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(958, 717);
            this.Controls.Add(this.tcDatosAdicionales);
            this.Controls.Add(this.lblReloj);
            this.Controls.Add(this.btnDarDeBaja);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.lblEstadoConexion);
            this.Controls.Add(this.btnBuscarDatos);
            this.Controls.Add(this.btnGuardarCambios);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.gpbSeleccionarUsuario);
            this.Controls.Add(this.gpbDatosPersonales);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmUsuario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Datos del Usuario";
            this.Load += new System.EventHandler(this.frmUsuario_Load);
            this.gpbDatosPersonales.ResumeLayout(false);
            this.gpbDatosPersonales.PerformLayout();
            this.gpbSeleccionarUsuario.ResumeLayout(false);
            this.tcDatosAdicionales.ResumeLayout(false);
            this.tpDomicilio.ResumeLayout(false);
            this.tpDomicilio.PerformLayout();
            this.tpContacto.ResumeLayout(false);
            this.tpContacto.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gpbDatosPersonales;
        private System.Windows.Forms.ComboBox cmbPerfil;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Label lblPerfil;
        private System.Windows.Forms.TextBox txtContrasenia;
        private System.Windows.Forms.Label lblContrasenia;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtDNI;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblDNI;
        private System.Windows.Forms.GroupBox gpbSeleccionarUsuario;
        private System.Windows.Forms.ComboBox cmbUsuario;
        private System.Windows.Forms.Button btnBuscarDatos;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Label lblEstadoConexion;
        private System.Windows.Forms.ComboBox cmbTipoContacto;
        private System.Windows.Forms.Label lblTipoContacto;
        private System.Windows.Forms.TextBox txtUsuarioRedSocial;
        private System.Windows.Forms.Label lblUsuarioRedSocial;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.ComboBox cmbRedSocial;
        private System.Windows.Forms.Label lblRedSocial;
        private System.Windows.Forms.TextBox txtMail;
        private System.Windows.Forms.Label lblMail;
        private System.Windows.Forms.ComboBox cmbTipoDomicilio;
        private System.Windows.Forms.Label lblTipoDomicilio;
        private System.Windows.Forms.CheckBox chkResidencia;
        private System.Windows.Forms.TextBox txtGeolocalizacion;
        private System.Windows.Forms.Label lblGeolocalizacion;
        private System.Windows.Forms.ComboBox cmbProvincia;
        private System.Windows.Forms.ComboBox cmbLocalidad;
        private System.Windows.Forms.Label lblProvincia;
        private System.Windows.Forms.Label lblLocalidad;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnGuardarCambios;
        private System.Windows.Forms.Button btnDarDeBaja;
        private System.Windows.Forms.Button btnAgregarContacto;
        private System.Windows.Forms.ComboBox cmbSeleccionarContacto;
        private System.Windows.Forms.Label lblSeleccionarContacto;
        private System.Windows.Forms.ComboBox cmbSelecionarDomicilio;
        private System.Windows.Forms.Label lblSeleccionarDomicilio;
        private System.Windows.Forms.Button btnAgregarDomicilio;
        private System.Windows.Forms.Label lblReloj;
        private System.Windows.Forms.TabControl tcDatosAdicionales;
        private System.Windows.Forms.TabPage tpDomicilio;
        private System.Windows.Forms.TabPage tpContacto;
        private System.Windows.Forms.Button btnGuardarDomicilio;
        private System.Windows.Forms.Button btnGuardarContacto;
        private System.Windows.Forms.Button btnEliminarDomicilio;
        private System.Windows.Forms.Button btnEliminarContacto;
        private System.Windows.Forms.Timer tmrHora;
    }
}