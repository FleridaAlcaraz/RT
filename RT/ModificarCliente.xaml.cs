using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace RT
{
    /// <summary>
    /// Lógica de interacción para ModificarCliente.xaml
    /// </summary>
    public partial class ModificarCliente : UserControl
    {
        private readonly int idCliente;
        public ModificarCliente(ClienteBusqueda cliente)
        {
            InitializeComponent();
            // Aquí puedes inicializar los campos de la ventana con los datos del cliente
            idCliente = cliente.Id;
            //aca hacen una consulta sql para llenar los campos de texto con los datos del cliente
            string nombreCompleto = "";
            string telefono = "";
            string Edad = "";
            string tutor = "";
            string tipoMembresia = "";
            string fechaInicio = "";
            string imc = "";
            string emergencia = "";
            string notas = "";
            
            txtNombreCompleto.Text = nombreCompleto;
            txtTelefono.Text = telefono;
            txtEdad.Text = Edad;
            txtTutor.Text = tutor;
            cmbTipoMembresia.SelectedItem = tipoMembresia;
            dpFechaInicio.SelectedDate = DateTime.Parse(fechaInicio);
            txtImc.Text = imc;
            txtEmergencia.Text = emergencia;
            txtNotas.Text = notas;
        }
        private void DatosBiometricos_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtImc == null) return;
            // checamos que metieron datos correctos a la bd
            bool pesoOk = double.TryParse(txtPeso.Text.Trim(), out double peso);
            bool estaturaOk = double.TryParse(txtEstatura.Text.Trim(), out double estatura);

            //si confirmamos que todo esta bien
            if (pesoOk && estaturaOk && peso > 0 && estatura > 0)
            {
                //calculamos el IMC y lo insertamos en el campo de texto
                double imc = peso / (estatura * estatura);
                txtImc.Text = imc.ToString("0.0");
            }
            else
            {
                txtImc.Text = "";
            }
        }

        //Si se ingresa una edad menor de edad, te pide lo  que es un tutor
        private void TxtEdad_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (panelMenorEdad == null) return;
            bool esNumero = int.TryParse(txtEdad.Text.Trim(), out int edad);
            if (esNumero && edad > 0 && edad < 18)
            {
                panelMenorEdad.Visibility = Visibility.Visible;
            }
            else
            {
                panelMenorEdad.Visibility = Visibility.Collapsed;
                txtTutor.Text = "";
            }
        }
        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            // Limpia los campos, lo normal
            txtNombreCompleto.Text = "";
            txtTelefono.Text = "";
            cmbTipoMembresia.SelectedIndex = 2;
            dpFechaInicio.SelectedDate = DateTime.Today;
            txtPeso.Text = "";
            txtEstatura.Text = "";
            txtImc.Text = "";
            txtEmergencia.Text = "";
            txtNotas.Text = "";
        }

        
    }
}
