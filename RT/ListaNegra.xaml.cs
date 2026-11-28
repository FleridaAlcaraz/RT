using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class ListaNegra : UserControl
    {
        // SON DATOS DE PRUEBA, USTEDES LO SACAN DE LA BD
        int[] ids = { 4, 7 };
        string[] nombres = { "Omar Apodaca Romero", "Gabo Hernandez" };
        string[] telefonos = { "6689988776", "6682233445" };
        string[] fechasIngreso = { "14/04/2026", "02/05/2026" };
        string[] fechasBloqueo = { "14/04/2026", "02/05/2026" };
        string[] motivos = {
            "Daño intencional a equipo del gimnasio (rompió unas pesas al dejarlas caer con fuerza al piso).",
            "Incumplimiento reiterado del reglamento de convivencia dentro de las instalaciones."
        };
        string[] pruebas = {
            "Evidencia: Video de cámara de seguridad #3 y reporte firmado por el instructor de turno.",
            "Evidencia: Registro de incidencias en recepción y aviso administrativo."
        };

        public ListaNegra()
        {
            InitializeComponent();
            CargarTabla();
        }

        // llena la tabla
        private void CargarTabla()
        {
            List<FilaListaNegra> filas = new List<FilaListaNegra>();

            for (int i = 0; i < ids.Length; i++)
            {
                FilaListaNegra fila = new FilaListaNegra();
                fila.Indice = i;
                fila.Id = ids[i];
                fila.Nombre = nombres[i];
                fila.Telefono = telefonos[i];
                fila.FechaIngreso = fechasIngreso[i];
                filas.Add(fila);
            }

            icListaNegra.ItemsSource = filas;
        }

        //si se le da click al cliente se muestra a mejor detalle todo
        private void NombreCliente_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Tag == null) return;

            int idx = (int)btn.Tag;
            runClienteReporte.Text = nombres[idx] + " (ID: " + ids[idx] + ")";
            runFechaBloqueo.Text = fechasBloqueo[idx];
            txtMotivoReporte.Text = motivos[idx];
            txtPruebasAdjuntas.Text = pruebas[idx];
            panelModalReporte.Visibility = Visibility.Visible;
        }

        private void BtnCerrarReporte_Click(object sender, RoutedEventArgs e)
        {
            panelModalReporte.Visibility = Visibility.Collapsed;
        }
    }

    // no le muevan si no ocupa, es solo para la estructura visual
    public class FilaListaNegra
    {
        public int Indice { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string FechaIngreso { get; set; } = "";
    }
}