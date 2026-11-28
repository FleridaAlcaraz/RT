using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace RT
{
    public partial class GestionEjercicios : UserControl
    {
        // Son arreglos para meter los datos
        // solo es para el ejemplo Y YA
        int total = 3;
        string[] categorias = new string[20];
        string[] nombres = new string[20];
        string[] videos = new string[20];
        string[] descripciones = new string[20];

        string videoNuevo = "";
        string videoReemplazo = "";

        public GestionEjercicios()
        {
            InitializeComponent();
            CargarDatosEjemplo();
            LlenarCombo();
        }

        //ESTO SE PUEDE QUITAR Y MEJOR PONER ACA EL LLENADO DE LOS EJERCICIOS
        // DIRECTOS DE LA BASE DE DATOS
        private void CargarDatosEjemplo()
        {
            categorias[0] = "Pecho";
            nombres[0] = "Press de Banca";
            videos[0] = "press_banca.mp4";
            descripciones[0] = "Bajar la barra controlado al pecho.";

            categorias[1] = "Pierna";
            nombres[1] = "Sentadilla Libre";
            videos[1] = "sentadilla.mp4";
            descripciones[1] = "Espalda recta al bajar.";

            categorias[2] = "Espalda";
            nombres[2] = "Remo con Barra";
            videos[2] = "remo_barra.mp4";
            descripciones[2] = "Jalar hacia el abdomen.";
        }

        private void LlenarCombo()
        {
            cmbEjercicioEditar.Items.Clear();

            for (int i = 0; i < total; i++)
            {
                cmbEjercicioEditar.Items.Add(nombres[i] + " (" + categorias[i] + ")");
            }
        }

        // no le muevan, es para el video
        private string ElegirVideo()
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Videos (*.mp4;*.avi;*.mov)|*.mp4;*.avi;*.mov";

            if (dialogo.ShowDialog() == true)
            {
                return Path.GetFileName(dialogo.FileName);
            }

            return "";
        }
        // no le muevan, es para el video
        private void BtnSubirVideoNuevo_Click(object sender, RoutedEventArgs e)
        {
            string elegido = ElegirVideo();
            if (elegido != "")
            {
                videoNuevo = elegido;
                lblVideoNuevo.Text = videoNuevo;
            }
        }

        private void BtnAgregarEjercicio_Click(object sender, RoutedEventArgs e)
        {
            // actualicen aca todo (guardar nuevo ejercicio y video en BD/almacenamiento)
            if (total >= 20) return;

            ComboBoxItem catItem = (ComboBoxItem)cmbCategoriaNuevo.SelectedItem;
            categorias[total] = catItem.Content.ToString();
            nombres[total] = txtNombreNuevo.Text.Trim();
            videos[total] = videoNuevo;
            descripciones[total] = txtDescripcionNuevo.Text.Trim();
            total++;

            txtNombreNuevo.Text = "";
            txtDescripcionNuevo.Text = "";
            videoNuevo = "";
            lblVideoNuevo.Text = "Ningún archivo seleccionado";

            LlenarCombo();
            MessageBox.Show("Ejercicio agregado.");
        }

        // NO LE MUEVAN, CARGA DATOS ESTA MAE
        private void CmbEjercicioEditar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int idx = cmbEjercicioEditar.SelectedIndex;
            if (idx < 0)
            {
                panelCamposEditar.Visibility = Visibility.Collapsed;
                return;
            }

            panelCamposEditar.Visibility = Visibility.Visible;
            txtNombreEditar.Text = nombres[idx];
            txtDescripcionEditar.Text = descripciones[idx];
            runVideoActual.Text = videos[idx];

            videoReemplazo = "";
            lblVideoReemplazo.Text = "Sin cambio de video";

            for (int i = 0; i < cmbCategoriaEditar.Items.Count; i++)
            {
                ComboBoxItem item = (ComboBoxItem)cmbCategoriaEditar.Items[i];
                if (item.Content.ToString() == categorias[idx])
                {
                    cmbCategoriaEditar.SelectedIndex = i;
                    break;
                }
            }
        }

        private void BtnReemplazarVideo_Click(object sender, RoutedEventArgs e)
        {
            string elegido = ElegirVideo();
            if (elegido != "")
            {
                videoReemplazo = elegido;
                lblVideoReemplazo.Text = "Nuevo: " + videoReemplazo;
            }
        }

        private void BtnGuardarCambios_Click(object sender, RoutedEventArgs e)
        {
            // actualicen aca todo (actualizar ejercicio y borrar/reemplazar video viejo)
            int idx = cmbEjercicioEditar.SelectedIndex;
            if (idx < 0) return;

            ComboBoxItem catItem = (ComboBoxItem)cmbCategoriaEditar.SelectedItem;
            categorias[idx] = catItem.Content.ToString();
            nombres[idx] = txtNombreEditar.Text.Trim();
            descripciones[idx] = txtDescripcionEditar.Text.Trim();

            if (videoReemplazo != "")
            {
                videos[idx] = videoReemplazo;
                runVideoActual.Text = videos[idx];
                videoReemplazo = "";
                lblVideoReemplazo.Text = "Video reemplazado.";
            }

            LlenarCombo();
            cmbEjercicioEditar.SelectedIndex = idx;
            MessageBox.Show("Cambios guardados.");
        }
    }
}