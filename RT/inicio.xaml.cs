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
    /// Lógica de interacción para inicio.xaml
    /// </summary>
    public partial class inicio : Window
    {
        public inicio()
        {
            InitializeComponent();
        }
        //public static string conexion { get; set; } = "Server=localhost\\SQLEXPRESS;Database=rt;Integrated Security=true;TrustServerCertificate=true;";
        public static string conexion { get; set; } = "Server=25.1.122.55,1433;Database=rt;User Id=sa;Password=sqlSA%; TrustServerCertificate=true;";

        private void MenuOpcion_Click(object sender, RoutedEventArgs e)
        {
            Button boton = (Button)sender;
            if (boton.Name == "btnBuscar")
            {
                ContenedorVistas.Content = new buscar();
            }
            else if (boton.Name == "btnAsignarRutina")
            {
                ContenedorVistas.Content = new AsignarRutina();
            }
            else if (boton.Name == "btnInhabilitar")
            {
                ContenedorVistas.Content = new inhabilitar();
            }
            else if (boton.Name == "btnListaNegra")
            {
                ContenedorVistas.Content = new ListaNegra();
            }
            else if (boton.Name == "btnAgregarEjercicio")
            {
                ContenedorVistas.Content = new GestionEjercicios();
            }
            else if (boton.Name == "btnRegistrarIngreso")
            {
                ContenedorVistas.Content = new Ingreso();
            }
            else if (boton.Name == "btnRegistrarEgreso")
            {
                ContenedorVistas.Content = new Egreso();
            }
            else if (boton.Name == "btnInventario")
            {
                ContenedorVistas.Content = new Inventario();
            }
            else if (boton.Name == "btnReportes")
            {
                ContenedorVistas.Content = new Reporte();
            }
        }

        private void Imagen_clickLogo(object sender, RoutedEventArgs e)
        {
            MainWindow inicio = new MainWindow();
            inicio.Show();
            this.Close();
        }
    }
}
