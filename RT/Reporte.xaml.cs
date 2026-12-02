using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Microsoft.Data.SqlClient;

namespace RT
{
    public partial class Reporte : UserControl
    {
        private List<ColumnasReporte> _ultimoEgresos = new List<ColumnasReporte>();
        private List<ColumnasReporte> _ultimoIngresos = new List<ColumnasReporte>();
        private double _ultimaSumaEgresos = 0;
        private double _ultimaSumaIngresos = 0;
        private string _ultimoRangoTexto = "";

        public Reporte()
        {
            InitializeComponent();
            panelResultadoReporte.Visibility = Visibility.Collapsed;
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
                                    MontoTexto = $"$ {monto:0.00} MXN"
                                };

                                listaEgresos.Add(fila);
                                sumaEgresos += monto;
                            }
                        }
                    }

                    List<ColumnasReporte> listaIngresos = new List<ColumnasReporte>();
                    double sumaIngresos = 0;

                    // La tabla Ingresos no tiene columna de método de pago; se clasifica por referencia FK
                    const string sqlIngresos = @"
                        SELECT nombre, fecha, monto,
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
                                    MontoTexto = $"$ {monto:0.00} MXN"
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
                    lblTotalEgresos.Text = $"TOTAL DE EGRESOS: $ {sumaEgresos:0.00} MXN";

                    icIngresos.ItemsSource = listaIngresos;
                    lblTotalIngresos.Text = $"TOTAL DE INGRESOS: $ {sumaIngresos:0.00} MXN";

                    double gananciaNeta = sumaIngresos - sumaEgresos;
                    lblGananciaNeta.Text = $"GANANCIA NETA: $ {gananciaNeta:0.00} MXN";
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

                FlowDocument doc = ConstruirDocumentoReporte();
                GuardarFlowDocumentComoPdf(doc, rutaCompletaPdf);

                MessageBox.Show($"Reporte PDF generado en:\n{rutaCompletaPdf}", "PDF Generado", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo generar el PDF: " + ex.Message, "Error PDF", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string ObtenerCarpetaDescargas()
        {
            // Ruta estándar de Descargas del perfil de usuario en Windows
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return Path.Combine(userProfile, "Downloads");
        }

        private FlowDocument ConstruirDocumentoReporte()
        {
            double gananciaNeta = _ultimaSumaIngresos - _ultimaSumaEgresos;

            FlowDocument doc = new FlowDocument
            {
                PageWidth = 816,   // ~8.5 in a 96 DPI
                PageHeight = 1056, // ~11 in a 96 DPI
                PagePadding = new Thickness(48),
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 12
            };

            doc.Blocks.Add(new Paragraph(new Run("REPORTE FINANCIERO - RT GYM"))
            {
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 4)
            });

            doc.Blocks.Add(new Paragraph(new Run(_ultimoRangoTexto))
            {
                FontSize = 11,
                Foreground = Brushes.DimGray,
                Margin = new Thickness(0, 0, 0, 16)
            });

            doc.Blocks.Add(CrearTablaSeccion("INGRESOS", _ultimoIngresos));
            doc.Blocks.Add(new Paragraph(new Run($"TOTAL DE INGRESOS: $ {_ultimaSumaIngresos:0.00} MXN"))
            {
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 6, 0, 18)
            });

            doc.Blocks.Add(CrearTablaSeccion("EGRESOS", _ultimoEgresos));
            doc.Blocks.Add(new Paragraph(new Run($"TOTAL DE EGRESOS: $ {_ultimaSumaEgresos:0.00} MXN"))
            {
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 6, 0, 18)
            });

            doc.Blocks.Add(new Paragraph(new Run($"GANANCIA NETA: $ {gananciaNeta:0.00} MXN"))
            {
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 8, 0, 0)
            });

            return doc;
        }

        private static Table CrearTablaSeccion(string titulo, List<ColumnasReporte> filas)
        {
            Table tabla = new Table
            {
                CellSpacing = 0,
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(0.5),
                Margin = new Thickness(0, 4, 0, 4)
            };

            string[] headers = { titulo, "Método / Tipo", "Fecha", "Hora", "Monto" };
            foreach (string _ in headers)
            {
                tabla.Columns.Add(new TableColumn());
            }

            TableRowGroup headerGroup = new TableRowGroup();
            TableRow headerRow = new TableRow { Background = Brushes.LightGray };
            foreach (string h in headers)
            {
                headerRow.Cells.Add(new TableCell(new Paragraph(new Run(h)) { FontWeight = FontWeights.Bold, Margin = new Thickness(6, 4, 6, 4) }));
            }
            headerGroup.Rows.Add(headerRow);
            tabla.RowGroups.Add(headerGroup);

            TableRowGroup bodyGroup = new TableRowGroup();
            if (filas.Count == 0)
            {
                TableRow emptyRow = new TableRow();
                TableCell emptyCell = new TableCell(new Paragraph(new Run("Sin registros en el rango seleccionado.")) { FontStyle = FontStyles.Italic, Margin = new Thickness(6, 4, 6, 4) })
                {
                    ColumnSpan = headers.Length
                };
                emptyRow.Cells.Add(emptyCell);
                bodyGroup.Rows.Add(emptyRow);
            }
            else
            {
                foreach (ColumnasReporte item in filas)
                {
                    TableRow row = new TableRow();
                    row.Cells.Add(new TableCell(new Paragraph(new Run(item.Nombre)) { Margin = new Thickness(6, 3, 6, 3) }));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(item.Metodo)) { Margin = new Thickness(6, 3, 6, 3) }));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(item.Fecha)) { Margin = new Thickness(6, 3, 6, 3) }));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(item.Hora)) { Margin = new Thickness(6, 3, 6, 3) }));
                    row.Cells.Add(new TableCell(new Paragraph(new Run(item.MontoTexto)) { Margin = new Thickness(6, 3, 6, 3) }));
                    bodyGroup.Rows.Add(row);
                }
            }

            tabla.RowGroups.Add(bodyGroup);
            return tabla;
        }

        private static void GuardarFlowDocumentComoPdf(FlowDocument doc, string rutaPdf)
        {
            LocalPrintServer printServer = new LocalPrintServer();
            PrintQueue queue = null;

            foreach (PrintQueue pq in printServer.GetPrintQueues(new[] { EnumeratedPrintQueueTypes.Local, EnumeratedPrintQueueTypes.Connections }))
            {
                if (string.Equals(pq.Name, "Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase))
                {
                    queue = pq;
                    break;
                }
            }

            if (queue == null)
            {
                throw new InvalidOperationException("No se encontró la impresora 'Microsoft Print to PDF' en el sistema.");
            }

            PrintTicket ticket = queue.DefaultPrintTicket;
            ticket.PageOrientation = PageOrientation.Portrait;

            // Diálogo interactivo de Windows:
            PrintDialog dialog = new PrintDialog
            {
                PrintQueue = queue,
                PrintTicket = ticket
            };

            // Nota: 'Microsoft Print to PDF' en Windows normalmente solicita nombre de archivo.
            IDocumentPaginatorSource idpSource = doc;
            dialog.PrintDocument(idpSource.DocumentPaginator, "Reporte RT GYM");

            _ = rutaPdf;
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