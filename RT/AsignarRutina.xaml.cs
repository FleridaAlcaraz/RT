using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class AsignarRutina : UserControl
    {
        // son datos de ejemplo USTEDES LOS SACAN DE LAS BASES DE DATOS
        string[] musculos = { "Pecho", "Pecho", "Pierna", "Espalda" };
        string[] ejercicios = { "Press de Banca", "Aperturas con Mancuerna", "Sentadilla Libre", "Remo con Barra" };
        string[] circuitos = { "4", "3", "4", "4" };
        string[] reps = { "12", "15", "10", "12" };
        bool[] enRutina = { false, false, false, false };

        List<ItemEjercicio> rutina = new List<ItemEjercicio>();

        public AsignarRutina()
        {
            InitializeComponent();
            RefrescarListas();
        }

        private void BtnBuscarCliente_Click(object sender, RoutedEventArgs e)
        {
            // actualicen aca todo (buscar cliente en BD y poner su nombre en lblClienteNombre)
            lblClienteNombre.Text = " " + txtBuscarCliente.Text.Trim();
            panelFormularioRutina.Visibility = Visibility.Visible;
        }

        //FILTRA EJERCICIOS POR MUSCULO NO LE MUEVAN
        private void FiltroMusculo_Changed(object sender, RoutedEventArgs e)
        {
            if (icEjerciciosDisponibles == null) return;
            RefrescarListas();
        }
        // DISE;O NO LE MUEVAN PORFA
        private void BtnAnadir_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            ItemEjercicio elegido = (ItemEjercicio)btn.Tag;
            int idx = elegido.Indice;

            enRutina[idx] = true;

            ItemEjercicio nuevo = new ItemEjercicio();
            nuevo.Indice = idx;
            nuevo.Musculo = musculos[idx];
            nuevo.NombreEjercicio = ejercicios[idx];
            nuevo.Circuitos = circuitos[idx];
            nuevo.Repeticiones = reps[idx];
            nuevo.DetalleEjercicio = "";

            rutina.Add(nuevo);
            RefrescarListas();
        }
        int cantidad = 0; //variable para saber el numero de circuitos por rutina
        private void BtnSubirCant_Click(object sender, RoutedEventArgs e)
        {
            cantidad++;
            txtCircuito.Text = cantidad.ToString();
        }
        // Calculo de CANTIDAD NO TOCAR
        private void BtnBajarCant_Click(object sender, RoutedEventArgs e)
        {
            if (cantidad > 1)
            {
                cantidad--;
                txtCircuito.Text = cantidad.ToString();
            }
        }
        // Calculo de CANTIDAD NO TOCAR
        private void TxtCantidadInsumo_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(txtCircuito.Text, out int num) && num > 0)
            {
                cantidad = num;
            }
            else
            {
                cantidad = 1;
            }
        }
        //DISE;O NO LE MUEVAN PORFA AEMNOS QUE SEA SUPER NECESARIO
        private void BtnQuitar_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            ItemEjercicio elegido = (ItemEjercicio)btn.Tag;

            enRutina[elegido.Indice] = false;
            rutina.Remove(elegido);
            RefrescarListas();
        }

        // VA REFRESCANDO LA LISTA DE EJERCICIO
        private void RefrescarListas()
        {
            List<ItemEjercicio> disponibles = new List<ItemEjercicio>();

            for (int i = 0; i < ejercicios.Length; i++)
            {
                if (enRutina[i] == true) continue;

                bool mostrar = false;
                if (musculos[i] == "Pecho" && chkPecho.IsChecked == true) mostrar = true;
                if (musculos[i] == "Pierna" && chkPierna.IsChecked == true) mostrar = true;
                if (musculos[i] == "Espalda" && chkEspalda.IsChecked == true) mostrar = true;

                if (mostrar)
                {
                    ItemEjercicio item = new ItemEjercicio();
                    item.Indice = i;
                    item.Musculo = musculos[i];
                    item.NombreEjercicio = ejercicios[i];
                    item.Circuitos = circuitos[i];
                    item.Repeticiones = reps[i];
                    disponibles.Add(item);
                }
            }

            icEjerciciosDisponibles.ItemsSource = disponibles;
            icRutinaCliente.ItemsSource = null;
            icRutinaCliente.ItemsSource = rutina;

            if (panelConfigRutina != null)
            {
                if (rutina.Count > 0)
                    panelConfigRutina.Visibility = Visibility.Visible;
                else
                    panelConfigRutina.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnGuardarRutina_Click(object sender, RoutedEventArgs e)
        {
            // actualicen aca todo (guardar la rutina y cada ejercicio en BD)
            MessageBox.Show("Rutina guardada.");
        }
    }

    // LO USO PARA LA ESTRUCTURA VISUAL DEL ASIGNADO DE RUTINAS
    public class ItemEjercicio
    {
        public int Indice { get; set; }
        public string Musculo { get; set; } = "";
        public string NombreEjercicio { get; set; } = "";
        public string Circuitos { get; set; } = "";
        public string Repeticiones { get; set; } = "";
        public string DetalleEjercicio { get; set; } = "";
    }
}