using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class Egreso : UserControl
    {
        public Egreso()
        {
            InitializeComponent();
        }

        private void BtnRegistrarEgreso_Click(object sender, RoutedEventArgs e)
        {
            string tipo = "Servicios";

            if (rbInsumos.IsChecked == true)
            {
                tipo = "Insumos";
            }
            else if (rbMantenimiento.IsChecked == true)
            {
                tipo = "Mantenimiento";
            }

            MessageBox.Show("Egreso registrado (" + tipo + ": $" + txtMontoEgreso.Text.Trim() + ").");
            txtMontoEgreso.Text = "0.00";
        }
    }
}