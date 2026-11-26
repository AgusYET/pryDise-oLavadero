namespace pryDiseñoLavadero
{
    partial class frmLavados
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCliente = new Label();
            lblPatente = new Label();
            lblServicio = new Label();
            lblVehiculos = new Label();
            txtCliente = new TextBox();
            txtPatente = new TextBox();
            txtCantidad = new TextBox();
            cboServicios = new ComboBox();
            gpbEntrega = new GroupBox();
            rdbExpress = new RadioButton();
            rdbNormal = new RadioButton();
            chbFrecuente = new CheckBox();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            gpbDatos = new GroupBox();
            lblSubtotal = new Label();
            lblDescuento = new Label();
            lblRecargo = new Label();
            lblTotal = new Label();
            gpbImporte = new GroupBox();
            lblTitulo = new Label();
            gpbEntrega.SuspendLayout();
            gpbDatos.SuspendLayout();
            gpbImporte.SuspendLayout();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(36, 21);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(49, 17);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "cliente: ";
            // 
            // lblPatente
            // 
            lblPatente.AutoSize = true;
            lblPatente.Location = new Point(36, 61);
            lblPatente.Name = "lblPatente";
            lblPatente.Size = new Size(50, 17);
            lblPatente.TabIndex = 2;
            lblPatente.Text = "Patente";
            // 
            // lblServicio
            // 
            lblServicio.AutoSize = true;
            lblServicio.Location = new Point(36, 96);
            lblServicio.Name = "lblServicio";
            lblServicio.Size = new Size(58, 17);
            lblServicio.TabIndex = 4;
            lblServicio.Text = "Servicio: ";
            // 
            // lblVehiculos
            // 
            lblVehiculos.AutoSize = true;
            lblVehiculos.Location = new Point(12, 134);
            lblVehiculos.Name = "lblVehiculos";
            lblVehiculos.Size = new Size(101, 17);
            lblVehiculos.TabIndex = 6;
            lblVehiculos.Text = "Vehiculos (1 a 5): ";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(116, 13);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(163, 24);
            txtCliente.TabIndex = 1;
            // 
            // txtPatente
            // 
            txtPatente.Location = new Point(116, 53);
            txtPatente.Name = "txtPatente";
            txtPatente.Size = new Size(103, 24);
            txtPatente.TabIndex = 3;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(116, 134);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(54, 24);
            txtCantidad.TabIndex = 7;
            // 
            // cboServicios
            // 
            cboServicios.FormattingEnabled = true;
            cboServicios.Items.AddRange(new object[] { "Lavado exterior", "Lavado con encerrado", "Lavado completo" });
            cboServicios.Location = new Point(116, 96);
            cboServicios.Name = "cboServicios";
            cboServicios.Size = new Size(163, 25);
            cboServicios.TabIndex = 5;
            // 
            // gpbEntrega
            // 
            gpbEntrega.Controls.Add(rdbExpress);
            gpbEntrega.Controls.Add(rdbNormal);
            gpbEntrega.Location = new Point(73, 163);
            gpbEntrega.Name = "gpbEntrega";
            gpbEntrega.Size = new Size(353, 54);
            gpbEntrega.TabIndex = 8;
            gpbEntrega.TabStop = false;
            gpbEntrega.Text = "Entrega";
            // 
            // rdbExpress
            // 
            rdbExpress.AutoSize = true;
            rdbExpress.Location = new Point(210, 22);
            rdbExpress.Name = "rdbExpress";
            rdbExpress.Size = new Size(106, 21);
            rdbExpress.TabIndex = 1;
            rdbExpress.TabStop = true;
            rdbExpress.Text = "Express (+25%)";
            rdbExpress.UseVisualStyleBackColor = true;
            // 
            // rdbNormal
            // 
            rdbNormal.AutoSize = true;
            rdbNormal.Location = new Point(47, 22);
            rdbNormal.Name = "rdbNormal";
            rdbNormal.Size = new Size(68, 21);
            rdbNormal.TabIndex = 0;
            rdbNormal.TabStop = true;
            rdbNormal.Text = "Normal";
            rdbNormal.UseVisualStyleBackColor = true;
            // 
            // chbFrecuente
            // 
            chbFrecuente.AutoSize = true;
            chbFrecuente.Location = new Point(73, 219);
            chbFrecuente.Name = "chbFrecuente";
            chbFrecuente.Size = new Size(186, 21);
            chbFrecuente.TabIndex = 9;
            chbFrecuente.Text = "Cliente Frecuente - (5% extra)";
            chbFrecuente.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(73, 246);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(146, 47);
            btnCalcular.TabIndex = 10;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(280, 246);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(146, 47);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // gpbDatos
            // 
            gpbDatos.Controls.Add(btnLimpiar);
            gpbDatos.Controls.Add(btnCalcular);
            gpbDatos.Controls.Add(chbFrecuente);
            gpbDatos.Controls.Add(gpbEntrega);
            gpbDatos.Controls.Add(cboServicios);
            gpbDatos.Controls.Add(txtCantidad);
            gpbDatos.Controls.Add(txtPatente);
            gpbDatos.Controls.Add(txtCliente);
            gpbDatos.Controls.Add(lblVehiculos);
            gpbDatos.Controls.Add(lblServicio);
            gpbDatos.Controls.Add(lblPatente);
            gpbDatos.Controls.Add(lblCliente);
            gpbDatos.Font = new Font("Palatino Linotype", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            gpbDatos.Location = new Point(23, 51);
            gpbDatos.Name = "gpbDatos";
            gpbDatos.Size = new Size(534, 316);
            gpbDatos.TabIndex = 1;
            gpbDatos.TabStop = false;
            gpbDatos.Text = "Datos del Lavado";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(24, 19);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(62, 17);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "Subtotal: ";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(24, 50);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(69, 17);
            lblDescuento.TabIndex = 1;
            lblDescuento.Text = "Descuento: ";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(24, 80);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(58, 17);
            lblRecargo.TabIndex = 2;
            lblRecargo.Text = "Recargo: ";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(24, 113);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(44, 17);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Total: ";
            // 
            // gpbImporte
            // 
            gpbImporte.Controls.Add(lblTotal);
            gpbImporte.Controls.Add(lblRecargo);
            gpbImporte.Controls.Add(lblDescuento);
            gpbImporte.Controls.Add(lblSubtotal);
            gpbImporte.Font = new Font("Palatino Linotype", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            gpbImporte.Location = new Point(23, 373);
            gpbImporte.Name = "gpbImporte";
            gpbImporte.Size = new Size(534, 208);
            gpbImporte.TabIndex = 2;
            gpbImporte.TabStop = false;
            gpbImporte.Text = "IMPORTE";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial Narrow", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(165, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(240, 29);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "LAVADERO LOS ANDES";
            // 
            // frmLavados
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(584, 584);
            Controls.Add(lblTitulo);
            Controls.Add(gpbImporte);
            Controls.Add(gpbDatos);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmLavados";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lavaderos Los Andes - Registro de Lavados";
            gpbEntrega.ResumeLayout(false);
            gpbEntrega.PerformLayout();
            gpbDatos.ResumeLayout(false);
            gpbDatos.PerformLayout();
            gpbImporte.ResumeLayout(false);
            gpbImporte.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCliente;
        private Label lblPatente;
        private Label lblServicio;
        private Label lblVehiculos;
        private TextBox txtCliente;
        private TextBox txtPatente;
        private TextBox txtCantidad;
        private ComboBox cboServicios;
        private GroupBox gpbEntrega;
        private RadioButton rdbExpress;
        private RadioButton rdbNormal;
        private CheckBox chbFrecuente;
        private Button btnCalcular;
        private Button btnLimpiar;
        private GroupBox gpbDatos;
        private Label lblSubtotal;
        private Label lblDescuento;
        private Label lblRecargo;
        private Label lblTotal;
        private GroupBox gpbImporte;
        private Label lblTitulo;
    }
}
