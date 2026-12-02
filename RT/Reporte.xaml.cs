using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace RT
{
    public partial class Reporte : UserControl
    {
        private List<ColumnasReporte> _ultimoEgresos = new List<ColumnasReporte>();
        private List<ColumnasReporte> _ultimoIngresos = new List<ColumnasReporte>();
        private double _ultimaSumaEgresos = 0;
        private double _ultimaSumaIngresos = 0;
        private string _ultimoRangoTexto = "";
        private static bool _licenciaConfigurada = false;

        public Reporte()
        {
            InitializeComponent();
            ConfigurarLicenciaQuestPdf();
            panelResultadoReporte.Visibility = Visibility.Collapsed;
        }

        private static void ConfigurarLicenciaQuestPdf()
        {
            if (!_licenciaConfigurada)
            {
                QuestPDF.Settings.License = LicenseType.Community;
                _licenciaConfigurada = true;
            }
        }

        private void BtnValidarFecha_Click(object sender, RoutedEventArgs e)
        {
            if (dpFechaInicio.SelectedDate == null || dpFechaFin.SelectedDate == null)
            {
                MessageBox.Show("Selecciona fecha de inicio y fecha de fin.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime fechaInicio = dpFechaInicio.SelectedDate.Value.Date;
            DateTime fechaFin = dpFechaFin.SelectedDate.Value.Date;

            if (fechaFin < fechaInicio)
            {
                MessageBox.Show("La fecha de fin no puede ser menor que la fecha de inicio.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string inicioStr = fechaInicio.ToString("dd/MM/yyyy");
            string finStr = fechaFin.ToString("dd/MM/yyyy");

            _ultimoRangoTexto = $"RT GYM. Registros de la fecha del {inicioStr} a la fecha del {finStr}.";
            lblRangoReporte.Text = _ultimoRangoTexto;

            // Rango semiabierto [fechaInicio 00:00:00, (fechaFin + 1 día) 00:00:00)
            DateTime fechaFinExclusiva = fechaFin.AddDays(1);

            CargarTablas(fechaInicio, fechaFinExclusiva);
            panelResultadoReporte.Visibility = Visibility.Visible;
        }

        private void CargarTablas(DateTime fechaInicio, DateTime fechaFinExclusiva)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();

                    List<ColumnasReporte> listaEgresos = new List<ColumnasReporte>();
                    double sumaEgresos = 0;

                    const string sqlEgresos = @"
                        SELECT nombre, fecha, tipo, monto
                        FROM Egreso
                        WHERE fecha >= @FechaInicio AND fecha < @FechaFin
                        ORDER BY fecha ASC, id_egreso ASC;";

                    using (SqlCommand cmdEgresos = new SqlCommand(sqlEgresos, con))
                    {
                        cmdEgresos.Parameters.Add("@FechaInicio", System.Data.SqlDbType.DateTime).Value = fechaInicio;
                        cmdEgresos.Parameters.Add("@FechaFin", System.Data.SqlDbType.DateTime).Value = fechaFinExclusiva;

                        using (SqlDataReader reader = cmdEgresos.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime fechaHora = reader.GetDateTime(reader.GetOrdinal("fecha"));
                                double monto = Convert.ToDouble(reader["monto"]);

                                ColumnasReporte fila = new ColumnasReporte
                                {
                                    Nombre = reader["nombre"]?.ToString() ?? "",
                                    Metodo = reader["tipo"]?.ToString() ?? "",
                                    Fecha = fechaHora.ToString("dd/MM/yyyy"),
                                    Hora = fechaHora.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    MontoTexto = $"{monto:C} MXN"
                                };

                                listaEgresos.Add(fila);
                                sumaEgresos += monto;
                            }
                        }
                    }

                    List<ColumnasReporte> listaIngresos = new List<ColumnasReporte>();
                    double sumaIngresos = 0;

                    const string sqlIngresos = @"
                        SELECT
                            nombre,
                            fecha,
                            monto,
                            CASE
                                WHEN ISNULL(id_membresia, 0) > 0 THEN 'Membresía'
                                WHEN ISNULL(id_pago, 0) > 0 THEN 'Pago'
                                WHEN ISNULL(id_venta, 0) > 0 THEN 'Venta'
                                ELSE 'General'
                            END AS origen
                        FROM Ingresos
                        WHERE fecha >= @FechaInicio AND fecha < @FechaFin
                        ORDER BY fecha ASC, id_ingreso ASC;";

                    using (SqlCommand cmdIngresos = new SqlCommand(sqlIngresos, con))
                    {
                        cmdIngresos.Parameters.Add("@FechaInicio", System.Data.SqlDbType.DateTime).Value = fechaInicio;
                        cmdIngresos.Parameters.Add("@FechaFin", System.Data.SqlDbType.DateTime).Value = fechaFinExclusiva;

                        using (SqlDataReader reader = cmdIngresos.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime fechaHora = reader.GetDateTime(reader.GetOrdinal("fecha"));
                                double monto = Convert.ToDouble(reader["monto"]);

                                ColumnasReporte fila = new ColumnasReporte
                                {
                                    Nombre = reader["nombre"]?.ToString() ?? "",
                                    Metodo = reader["origen"]?.ToString() ?? "",
                                    Fecha = fechaHora.ToString("dd/MM/yyyy"),
                                    Hora = fechaHora.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                    MontoTexto = $"{monto:C} MXN"
                                };

                                listaIngresos.Add(fila);
                                sumaIngresos += monto;
                            }
                        }
                    }

                    _ultimoEgresos = listaEgresos;
                    _ultimoIngresos = listaIngresos;
                    _ultimaSumaEgresos = sumaEgresos;
                    _ultimaSumaIngresos = sumaIngresos;

                    icEgresos.ItemsSource = listaEgresos;
                    lblTotalEgresos.Text = $"TOTAL DE EGRESOS: {sumaEgresos:C} MXN";

                    icIngresos.ItemsSource = listaIngresos;
                    lblTotalIngresos.Text = $"TOTAL DE INGRESOS: {sumaIngresos:C} MXN";
                    
                    double gananciaNeta = sumaIngresos - sumaEgresos;

                    lblGananciaNeta.Text = gananciaNeta < 0
                        ? $"GANANCIA NETA: -{Math.Abs(gananciaNeta):C} MXN"
                        : $"GANANCIA NETA: {gananciaNeta:C} MXN";

                    // MessageBox.Show($"Ingresos: {sumaIngresos} | Egresos: {sumaEgresos} | Neto: {gananciaNeta}");
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar el reporte en la base de datos: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDescargarPdf_Click(object sender, RoutedEventArgs e)
        {
            if (panelResultadoReporte.Visibility != Visibility.Visible)
            {
                MessageBox.Show("Primero genera un reporte válido con un rango de fechas.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                string carpetaDescargas = ObtenerCarpetaDescargas();
                Directory.CreateDirectory(carpetaDescargas);

                string nombreArchivo = $"Reporte_RT_GYM_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                string rutaCompletaPdf = Path.Combine(carpetaDescargas, nombreArchivo);

                GenerarPdfConQuestPdf(rutaCompletaPdf);

                MessageBox.Show($"Reporte PDF guardado en:\n{rutaCompletaPdf}", "PDF Generado", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo generar el PDF: " + ex.Message, "Error PDF", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string ObtenerCarpetaDescargas()
        {
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return Path.Combine(userProfile, "Downloads");
        }

        private void GenerarPdfConQuestPdf(string rutaPdf)
        {
            ConfigurarLicenciaQuestPdf();
            double gananciaNeta = _ultimaSumaIngresos - _ultimaSumaEgresos;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.Margin(36);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("REPORTE FINANCIERO - RT GYM").FontSize(16).Bold();
                        col.Item().Text(_ultimoRangoTexto).FontSize(10).FontColor(Colors.Grey.Darken1);
                    });

                    page.Content().PaddingVertical(12).Column(col =>
                    {
                        col.Spacing(14);

                        col.Item().Text("INGRESOS").Bold().FontSize(12);
                        col.Item().Element(c => ComponerTablaQuestPdf(c, _ultimoIngresos));
                        col.Item().AlignRight().Text($"TOTAL DE INGRESOS: {_ultimaSumaIngresos:C} MXN").Bold();

                        col.Item().Text("EGRESOS").Bold().FontSize(12);
                        col.Item().Element(c => ComponerTablaQuestPdf(c, _ultimoEgresos));
                        col.Item().AlignRight().Text($"TOTAL DE EGRESOS: {_ultimaSumaEgresos:C} MXN").Bold();

                        string textoGananciaPdf = gananciaNeta < 0
                            ? $"GANANCIA NETA: -{Math.Abs(gananciaNeta):C} MXN"
                            : $"GANANCIA NETA: {gananciaNeta:C} MXN";

                        col.Item().PaddingTop(6).Text(textoGananciaPdf).FontSize(13).Bold();
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            })
            .GeneratePdf(rutaPdf);
        }

        private static void ComponerTablaQuestPdf(QuestPDF.Infrastructure.IContainer container, List<ColumnasReporte> filas)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(1.5f);
                    columns.ConstantColumn(75);
                    columns.ConstantColumn(70);
                    columns.ConstantColumn(95);
                });

                table.Header(header =>
                {
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Concepto").Bold();
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Método / Tipo").Bold();
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).AlignCenter().Text("Fecha").Bold();
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).AlignCenter().Text("Hora").Bold();
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).AlignRight().Text("Monto").Bold();
                });

                if (filas.Count == 0)
                {
                    table.Cell().ColumnSpan(5).Padding(6).Text("Sin registros en el rango seleccionado.").Italic();
                    return;
                }

                foreach (ColumnasReporte item in filas)
                {
                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Nombre);
                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Metodo);
                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignCenter().Text(item.Fecha);
                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignCenter().Text(item.Hora);
                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text(item.MontoTexto);
                }
            });
        }
    }

    public class ColumnasReporte
    {
        public string Nombre { get; set; } = "";
        public string Metodo { get; set; } = "";
        public string Fecha { get; set; } = "";
        public string Hora { get; set; } = "";
        public string MontoTexto { get; set; } = "";
    }
}