namespace pryDiseñoLavadero
{

    public partial class frmLavados: Form
    {
        public frmLavados()
        {
            InitializeComponent();

        }
        private void txtPatente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsLower(e.KeyChar))
            {
                e.KeyChar = Char.ToUpper(e.KeyChar);
            }

            if (!Char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtCliente.Text))
            {
                MessageBox.Show("Ingresá el nombre del cliente.");
                txtCliente.Focus();
                return;
            }

            string patente = txtPatente.Text.Trim().ToUpper();
            if (patente.Length < 6 || patente.Length > 7)
            {
                MessageBox.Show("La patente debe tener 6 o 7 caracteres.");
                txtPatente.Focus();
                return;
            }

            if (cboServicios.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboServicios.Text))
            {
                MessageBox.Show("Seleccioná un servicio.");
                cboServicios.Focus();
                return;
            }

            int cantidad = 0;
            if (string.IsNullOrWhiteSpace(txtCantidad.Text) || !int.TryParse(txtCantidad.Text, out cantidad) || cantidad < 1 || cantidad > 5)
            {
                MessageBox.Show("La cantidad de vehículos debe estar entre 1 y 5.");
                txtCantidad.Focus();
                return;
            }

            if (!rdbNormal.Checked && !rdbExpress.Checked)
            {
                MessageBox.Show("Seleccioná un tipo de entrega (Normal o Express).");
                rdbNormal.Focus();
                return;
            }

            // Variables de cálculo
            string servicio = cboServicios.Text;
            decimal precioUnitario = 0m;

            switch (servicio)
            {
                case "Lavado exterior":
                    precioUnitario = 8000m;
                    break;
                case "Lavado completo":
                    precioUnitario = 14000m;
                    break;
                case "Lavado con encerado":
                    precioUnitario = 20000m;
                    break;
            }

            decimal subtotal = precioUnitario * cantidad;

            decimal recargo = 0m;
            if (rdbExpress.Checked)
            {
                recargo = subtotal * 0.25m;
            }

            int porcentajeDescuento = 0;
            if (cantidad >= 2 && cantidad <= 3)
            {
                porcentajeDescuento = 10;
            }
            else if (cantidad >= 4 && cantidad <= 5)
            {
                porcentajeDescuento = 15;
            }

            if (chbFrecuente.Checked)
            {
                porcentajeDescuento += 5;
            }

            decimal importeDescuento = subtotal * porcentajeDescuento / 100m;
            decimal total = subtotal + recargo - importeDescuento;

            // Mostrar resultados en Labels
            lblSubtotal.Text = "$ " + subtotal.ToString("N2");
            lblRecargo.Text = "$ " + recargo.ToString("N2");
            lblDescuento.Text = porcentajeDescuento.ToString() + " % ($ " + importeDescuento.ToString("N2") + ")";
            lblTotal.Text = "$ " + total.ToString("N2");
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCliente.Clear();
            txtPatente.Clear();
            cboServicios.SelectedIndex = -1;
            txtCantidad.Clear();
            rdbNormal.Checked = false;
            rdbExpress.Checked = false;
            chbFrecuente.Checked = false;

            lblSubtotal.Text = "$ 0,00";
            lblRecargo.Text = "$ 0,00";
            lblDescuento.Text = "0 % ($ 0,00)";
            lblTotal.Text = "$ 0,00";

            txtCliente.Focus();
        }

    }

      
}