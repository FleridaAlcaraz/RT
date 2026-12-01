using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;

namespace RT
{
    public partial class buscar : UserControl
    {
        // es solo una lista de datos de ejemplo
        private readonly List<ClienteBusqueda> clientes;

        public buscar()
        {
            InitializeComponent();

            // solo es dise;o, registra en la tabla
            clientes = new List<ClienteBusqueda>
            {
                new ClienteBusqueda
                {
                    Id = 1,
                    NombreCompleto = "Alejandra Lopez Medina",
                    Telefono = "6688112233",
                    Edad = 24,
                    Tutor = "N/A",
                    TipoMembresia = "Mes",
                    FechaInicio = DateTime.Today.AddDays(-10),
                    DatosBiometricos = "Peso: 62 kg | Estatura: 1.65 m | IMC: 22.8",
                    DetallesRutina = "Rutina Full Body - 4 días a la semana"
                },
                new ClienteBusqueda
                {
                    Id = 2,
                    NombreCompleto = "Jesus Rodriguez Quiros",
                    Telefono = "6684455667",
                    Edad = 16,
                    Tutor = "Carlos Rodriguez",
                    TipoMembresia = "Semana",
                    FechaInicio = DateTime.Today.AddDays(-8),
                    DatosBiometricos = "Peso: 78 kg | Estatura: 1.76 m | IMC: 25.2",
                    DetallesRutina = "Rutina Fuerza / Hipertrofia - 5 días a la semana"
                }
            };
            dgResultados.ItemsSource = clientes;
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            // actualicen aca todo si la búsqueda se hace directo en BD
            Filtrar();
        }
        ClienteBusqueda clienteParaListaNegra = null;
        string archivoPruebaAdjunto = "";

        private void BtnNuevoListaNegra(object sender, RoutedEventArgs e)
        {
            if (dgResultados.SelectedItem == null)
            {
                MessageBox.Show("Selecciona primero un cliente de la tabla.");
                return;
            }

            // Solo esta linea de abajo, abre lo que es el modal de lista negra, los demás datos se llenan en el modal
            clienteParaListaNegra = (ClienteBusqueda)dgResultados.SelectedItem;
            lblClienteSeleccionadoLN.Text = "Cliente: " + clienteParaListaNegra.NombreCompleto + " (ID: " + clienteParaListaNegra.Id + ")";
            dpFechaIngresoLN.SelectedDate = DateTime.Today;
            txtMotivoLN.Text = "";
            txtDescripcionPruebasLN.Text = "";
            archivoPruebaAdjunto = "";
            lblArchivoPruebaLN.Text = "Ningún archivo adjunto";

            panelModalListaNegra.Visibility = Visibility.Visible;
        }

        // No mover, es para adjuntar un archivo de prueba al reporte de lista negra
        private void BtnAdjuntarPrueba_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Todos los archivos (*.*)|*.*";

            if (dialogo.ShowDialog() == true)
            {
                archivoPruebaAdjunto = System.IO.Path.GetFileName(dialogo.FileName);
                lblArchivoPruebaLN.Text = archivoPruebaAdjunto;
            }
        }

        private void BtnConfirmarListaNegra_Click(object sender, RoutedEventArgs e)
        {
            if (txtMotivoLN.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el motivo del reporte.");
                return;
            }

            string fechaIngreso = DateTime.Today.ToString("dd/MM/yyyy");
            if (dpFechaIngresoLN.SelectedDate.HasValue)
            {
                fechaIngreso = dpFechaIngresoLN.SelectedDate.Value.ToString("dd/MM/yyyy");
            }

            string motivo = txtMotivoLN.Text.Trim();
            string descPruebas = txtDescripcionPruebasLN.Text.Trim();

            // actualicen aca todo para moverle a la bd
            MessageBox.Show("Cliente enviado a Lista Negra.");
            panelModalListaNegra.Visibility = Visibility.Collapsed;
        }

        //  Cierra el modal de lista negra 
        private void BtnCerrarModalLN_Click(object sender, RoutedEventArgs e)
        {
            panelModalListaNegra.Visibility = Visibility.Collapsed;
        }
        private void BtnAnadir_Cliente(object sender, RoutedEventArgs e)
        {
            Window ventanaPadre = Window.GetWindow(this);
            if (ventanaPadre != null)
            {
                ContentControl contenedor = ventanaPadre.FindName("ContenedorVistas") as ContentControl;
                if (contenedor != null)
                {
                    contenedor.Content = new AnadirCliente();
                }
            }
        }

        // NO LE MUEVAN, HACE QUE SI LE DES ENTER TAMBIEN SE ACTUALICE
        private void TxtBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Filtrar();
            }
        }

        private void Filtrar()
        {
            // actualicen aca todo (consultar clientes filtrados en BD)
            string texto = txtBusqueda.Text.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                dgResultados.ItemsSource = clientes;
                return;
            }

            bool esId = int.TryParse(texto, out int idBuscado);

            List<ClienteBusqueda> resultados = new List<ClienteBusqueda>();
            // hace una lectura rapida para confirmar los que se parecen
            for (int i = 0; i < clientes.Count; i++)
            {
                ClienteBusqueda c = clientes[i];
                bool coincideId = esId && c.Id == idBuscado;
                bool coincideNombre = c.NombreCompleto.ToLower().Contains(texto.ToLower());
                if (coincideId || coincideNombre)
                {
                    resultados.Add(c);
                }
            }

            dgResultados.ItemsSource = resultados;
        }

        // NO LE MUEVAN ES LA LISRA RAPIDA DE DETALLE EXTENDIDO
        private void DgResultados_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgResultados.SelectedItem is ClienteBusqueda cliente)
            {
                MessageBox.Show(
                    $"Datos biométricos:\n{cliente.DatosBiometricos}\n\n" +
                    $"Detalles de rutina:\n{cliente.DetallesRutina}",
                    $"{cliente.Id} - {cliente.NombreCompleto}",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void BtnMandarListaNegra_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Tag == null) return;

            ClienteBusqueda cliente = (ClienteBusqueda)btn.Tag;
            //Metan los datos que van aca en la lista negra, es solo un ejemplo
            MessageBox.Show(
                "Cliente marcado para Lista Negra:\n" +
                "ID: " + cliente.Id + "\n" +
                "Nombre: " + cliente.NombreCompleto + "\n" +
                "Edad: " + cliente.Edad + " | Tutor: " + cliente.Tutor
            );
        }
    }

    // no le muevam, es la estructura para el vistazo
    public class ClienteBusqueda
    {
        public int Id { get; set; }
        public int Edad { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Tutor { get; set; } = string.Empty;
        public string TipoMembresia { get; set; } = "Mes";
        public DateTime FechaInicio { get; set; }
        public string DatosBiometricos { get; set; } = string.Empty;
        public string DetallesRutina { get; set; } = string.Empty;
        public int DiasVigentes
        {
            get
            {
                int duracion = TipoMembresia.Trim().ToLower() switch
                {
                    "día" or "dia" => 1,
                    "semana" => 7,
                    "mes" => 30,
                    _ => 30
                };

                int transcurridos = Math.Max(0, (DateTime.Today - FechaInicio.Date).Days);
                return Math.Max(0, duracion - transcurridos);
            }
        }
        public bool EsVigente => DiasVigentes > 0;
        public string EstadoMembresia => EsVigente ? "Vigente" : "No vigente";
    }
}