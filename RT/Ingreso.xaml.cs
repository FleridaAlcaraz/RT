using System;
using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class Ingreso : UserControl
    {
        // Datos de ejemplo solo para que vean lo bonito que se ve muejej
        //ACA METER LO DE LA BASE DE DATOS
        string[] productos = { "Agua 1L", "Power 1L", "Barra de proteína" };
        double[] precios = { 12.00, 25.00, 35.00 };
        double precioActual = 12.00;
        int cantidadActual = 1;

        public Ingreso()
        {
            InitializeComponent();
            // esto es dise;o, para la cosa esta al momento de inicializarse con la fecha
            dpFechaPago.SelectedDate = DateTime.Today;
            lblFechaInsumo.Text = DateTime.Today.ToString("d/MM/yyyy");
        }

        // EJEM, no se mueve, dise;o
        // pone el panel en especifico que sea
        private void CmbTipoIngreso_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (panelMembresia == null || panelInsumo == null || panelOtro == null) return;

            panelMembresia.Visibility = Visibility.Collapsed;
            panelInsumo.Visibility = Visibility.Collapsed;
            panelOtro.Visibility = Visibility.Collapsed;

            int opcion = cmbTipoIngreso.SelectedIndex;

            if (opcion == 0)
            {
                panelMembresia.Visibility = Visibility.Visible;
            }
            else if (opcion == 1)
            {
                panelInsumo.Visibility = Visibility.Visible;
            }
            else if (opcion == 2)
            {
                panelOtro.Visibility = Visibility.Visible;
            }
        }

        // Va actualizando el precio en insumo
        private void CmbProductoInsumo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lblProductoTabla == null) return;

            int idx = cmbProductoInsumo.SelectedIndex;
            if (idx >= 0 && idx < productos.Length)
            {
                lblProductoTabla.Text = productos[idx];
                precioActual = precios[idx];
                lblPrecioTabla.Text = "$" + precioActual.ToString("0.00");
                ActualizarTotal();
            }
        }

        // Calculo de CANTIDAD NO TOCAR
        private void BtnSubirCant_Click(object sender, RoutedEventArgs e)
        {
            cantidadActual++;
            txtCantidadInsumo.Text = cantidadActual.ToString();
            ActualizarTotal();
        }
        // Calculo de CANTIDAD NO TOCAR
        private void BtnBajarCant_Click(object sender, RoutedEventArgs e)
        {
            if (cantidadActual > 1)
            {
                cantidadActual--;
                txtCantidadInsumo.Text = cantidadActual.ToString();
                ActualizarTotal();
            }
        }
        // Calculo de CANTIDAD NO TOCAR
        private void TxtCantidadInsumo_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (lblTotalTabla == null) return;

            if (int.TryParse(txtCantidadInsumo.Text, out int num) && num > 0)
            {
                cantidadActual = num;
            }
            else
            {
                cantidadActual = 1;
            }

            ActualizarTotal();
        }
        // Calculo de PRECIO NO TOCAR YA LO HACE SOLITO
        private void ActualizarTotal()
        {
            double total = precioActual * cantidadActual;
            lblTotalTabla.Text = "$" + total.ToString("0.00");
        }

        private void BtnRegistrarIngreso_Click(object sender, RoutedEventArgs e)
        {
            // actualicen aca todo (guardar ingreso y actualizar datos del cliente en BD)
            MessageBox.Show("Ingreso registrado con éxito.");
        }
    }
}