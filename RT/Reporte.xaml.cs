using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class Reporte : UserControl
    {
        // DATOS DE EJEMPLO PARA UN SOLO REPORTE
        string[] egresoNombre = { "Pago de Luz CFE", "Insumos de Limpieza" };
        string[] egresoMetodo = { "Efectivo", "Tarjeta" };
        string[] egresoFecha = { "10/05/2026", "15/05/2026" };
        string[] egresoHora = { "11:30 AM", "03:15 PM" };
        double[] egresoMonto = { 1450.00, 200.00 };
        string[] ingresoNombre = { "Alejandra Lopez (Mensual)", "Jesus Rodriguez (Semanal)", "Venta de Insumo (Proteína)" };
        string[] ingresoMetodo = { "Tarjeta", "Efectivo", "Efectivo" };
        string[] ingresoFecha = { "12/05/2026", "14/05/2026", "18/05/2026" };
        string[] ingresoHora = { "08:45 AM", "06:20 PM", "10:00 AM" };
        double[] ingresoMonto = { 700.00, 200.00, 850.00 };

        public Reporte()
        {
            InitializeComponent();
            CargarTablasEjemplo();
            panelResultadoReporte.Visibility = Visibility.Collapsed;
        }

        private void BtnValidarFecha_Click(object sender, RoutedEventArgs e)
        {
            // solo validacion
            if (dpFechaInicio.SelectedDate == null || dpFechaFin.SelectedDate == null)
            {
                MessageBox.Show("Selecciona fecha de inicio y fecha de fin.");
                return;
            }

            if (dpFechaFin.SelectedDate.Value < dpFechaInicio.SelectedDate.Value)
            {
                MessageBox.Show("La fecha de fin no puede ser menor que la fecha de inicio.");
                return;
            }

            string inicio = dpFechaInicio.SelectedDate.Value.ToString("dd/MM/yyyy");
            string fin = dpFechaFin.SelectedDate.Value.ToString("dd/MM/yyyy");

            // actualicen aca todo (consultar ingresos y egresos de BD entre inicio y fin)
            lblRangoReporte.Text = "RT GYM. Registros de la fecha del " + inicio + " a la fecha del " + fin + ".";
            CargarTablasEjemplo();
            panelResultadoReporte.Visibility = Visibility.Visible;
        }

        // NO LE MUEVAN ESTO ARMA LAS TABLAS Y LOS TOTALES RESPECTO A LO QUE TIENE
        private void CargarTablasEjemplo()
        {
            List<FilaReporte> listaEgresos = new List<FilaReporte>();
            double sumaEgresos = 0;

            for (int i = 0; i < egresoNombre.Length; i++)
            {
                FilaReporte fila = new FilaReporte();
                fila.Nombre = egresoNombre[i];
                fila.Metodo = egresoMetodo[i];
                fila.Fecha = egresoFecha[i];
                fila.Hora = egresoHora[i];
                fila.MontoTexto = "$ " + egresoMonto[i].ToString("0.00") + " MXN";
                listaEgresos.Add(fila);
                sumaEgresos = sumaEgresos + egresoMonto[i];
            }

            icEgresos.ItemsSource = listaEgresos;
            lblTotalEgresos.Text = "TOTAL DE EGRESOS: $ " + sumaEgresos.ToString("0.00") + " MXN";

            List<FilaReporte> listaIngresos = new List<FilaReporte>();
            double sumaIngresos = 0;

            for (int i = 0; i < ingresoNombre.Length; i++)
            {
                FilaReporte fila = new FilaReporte();
                fila.Nombre = ingresoNombre[i];
                fila.Metodo = ingresoMetodo[i];
                fila.Fecha = ingresoFecha[i];
                fila.Hora = ingresoHora[i];
                fila.MontoTexto = "$ " + ingresoMonto[i].ToString("0.00") + " MXN";
                listaIngresos.Add(fila);
                sumaIngresos = sumaIngresos + ingresoMonto[i];
            }

            icIngresos.ItemsSource = listaIngresos;
            lblTotalIngresos.Text = "TOTAL DE INGRESOS: $ " + sumaIngresos.ToString("0.00") + " MXN";

            double gananciaNeta = sumaIngresos - sumaEgresos;
            lblGananciaNeta.Text = "GANANCIA NETA: $ " + gananciaNeta.ToString("0.00") + " MXN";
        }

        private void BtnDescargarPdf_Click(object sender, RoutedEventArgs e)
        {
            // GENEREN EL PDF Y DESCARGUENLO 
            MessageBox.Show("Descarga de reporte en PDF lista para conectar.");
        }
    }

    // Es la estructura del reporte 
    public class FilaReporte
    {
        public string Nombre { get; set; } = "";
        public string Metodo { get; set; } = "";
        public string Fecha { get; set; } = "";
        public string Hora { get; set; } = "";
        public string MontoTexto { get; set; } = "";
    }
}