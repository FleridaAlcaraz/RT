using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class CorteCaja : UserControl
    {
        double montoInicial = 0.00;
        int totalTransacciones = 20;

        public CorteCaja()
        {
            InitializeComponent();
            lblTotalTransacciones.Text = totalTransacciones.ToString();
        }

        // no le muevan esto es la actualizacion del precio
        private void BtnSubirMonto_Click(object sender, RoutedEventArgs e)
        {
            montoInicial = montoInicial + 5.00;
            txtMontoInicial.Text = montoInicial.ToString("0.00");
            ActualizarTextoLetras();
        }
        // no le muevan esto es la actualizacion del precio
        private void BtnBajarMonto_Click(object sender, RoutedEventArgs e)
        {
            montoInicial = montoInicial - 5.00;
            if (montoInicial < 0)
            {
                montoInicial = 0.00;
            }
            txtMontoInicial.Text = montoInicial.ToString("0.00");
            ActualizarTextoLetras();
        }
        // no le muevan esto es la actualizacion del precio
        private void TxtMontoInicial_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (lblMontoLetras == null) return;

            if (double.TryParse(txtMontoInicial.Text, out double valor) && valor >= 0)
            {
                montoInicial = valor;
            }
            else
            {
                montoInicial = 0.00;
            }

            ActualizarTextoLetras();
        }
        // no le muevan esto es la actualizacion del precio
        private void ActualizarTextoLetras()
        {
            int entero = (int)montoInicial;
            if (entero == 0)
            {
                lblMontoLetras.Text = "($0 - Cero Pesos Mexicanos)";
            }
            else
            {
                lblMontoLetras.Text = "($" + entero + " Pesos Mexicanos)";
            }
        }

        private void BtnGenerarCorte_Click(object sender, RoutedEventArgs e)
        {
            // actualicen aca todo (consultar transacciones reales y guardar corte de caja)
            MessageBox.Show(
                "Corte de caja generado.\n" +
                "Monto inicial: $" + montoInicial.ToString("0.00") + "\n" +
                "Transacciones de hoy: " + totalTransacciones
            );
        }
    }
}