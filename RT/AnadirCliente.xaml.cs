using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using static System.Net.Mime.MediaTypeNames;

namespace RT
{
    public partial class AnadirCliente : UserControl
    {
        // Uso la clase que ya tenia en buscar para ahorrar codigo
        public static List<ClienteBusqueda> clientesRegistrados = new List<ClienteBusqueda>();
        int siguienteId = 3;

        public AnadirCliente()
        {
            InitializeComponent();
            // Es de dise;o, para meter la fecha de hoy
            dpFechaInicio.SelectedDate = DateTime.Today;
        }

        // Se supone, que si ingresas el peso yyyy la estatura te pone ya solo el imc
        // no lo probe como tal okay? no puedo compilar por la bd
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
        private void BtnGuardarCliente_Click(object sender, RoutedEventArgs e)
        {
            // recogemos los datos del form
            string nombre = txtNombreCompleto.Text.Trim();
            string edadTexto = txtEdad.Text.Trim();
            string tutor = txtTutor.Text.Trim();
            //valida el nombre
            if (nombre == "")
            {
                MessageBox.Show("Escribe el nombre completo del cliente.");
                return;
            }

            int edad = 0;
            //si es un numero valido, pues si agarra
            int.TryParse(edadTexto, out edad);
            if (!int.TryParse(edadTexto, out edad))
            {
                MessageBox.Show("Edad no valida");
                return;
            }
            if (edad > 0 && edad < 18 && tutor == "")
            {
                MessageBox.Show("Escribe el nombre del tutor para el menor de edad.");
                return;
            }

            // actualicen aca todo (guardar el nuevo cliente, su edad y tutor si aplica en BD)
            MessageBox.Show("Cliente guardado con éxito.");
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