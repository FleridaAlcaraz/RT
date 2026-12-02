using Microsoft.Data.SqlClient;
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

            // los clientes se cargan de la BD
            clientes = new List<ClienteBusqueda>();
            CargarClientes();
            dgResultados.ItemsSource = clientes;
        }

        // llena la lista de clientes desde la BD
        private void CargarClientes()
        {
            clientes.Clear();

            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();

                    // clientes + su membresia mas reciente (si no tienen, tipo y fecha vienen NULL)
                    string queryClientes =
                        "Select c.id_cliente, u.nombre, u.telefono, c.edad, c.tutorLegal, c.IMC, m.tipo, m.fechaInicio " +
                        "from Cliente c " +
                        "inner join Usuario u on u.id_usuario = c.id_usuario " +
                        "outer apply (select top 1 tipo, fechaInicio from Membresia " +
                        "             where id_cliente = c.id_cliente " +
                        "             order by fechaInicio desc, id_membresia desc) m " +
                        "where not exists (select 1 from ListaNegra l where l.id_cliente = c.id_cliente) " +
                        "order by c.id_cliente";

                    using (SqlDataReader reader = new SqlCommand(queryClientes, con).ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ClienteBusqueda c = new ClienteBusqueda();
                            c.Id = Convert.ToInt32(reader["id_cliente"]);
                            c.NombreCompleto = reader["nombre"].ToString();
                            c.Telefono = reader["telefono"].ToString();
                            c.Edad = Convert.ToInt32(reader["edad"]);

                            string tutor = reader["tutorLegal"].ToString().Trim();
                            c.Tutor = tutor == "" ? "N/A" : tutor;

                            if (reader["tipo"] != DBNull.Value)
                            {
                                c.TipoMembresia = reader["tipo"].ToString();
                                c.FechaInicio = Convert.ToDateTime(reader["fechaInicio"]);
                            }
                            else
                            {
                                // sin membresia: queda como no vigente
                                c.TipoMembresia = "Ninguna";
                                c.FechaInicio = DateTime.MinValue;
                            }

                            decimal imc = Convert.ToDecimal(reader["IMC"]);
                            c.DatosBiometricos = imc > 0 ? "IMC: " + imc.ToString("0.0") : "Sin datos biométricos";
                            c.DetallesRutina = "Sin rutina asignada";
                            clientes.Add(c);
                        }
                    }

                    // ultima rutina de cada cliente con sus ejercicios
                    string queryRutinas =
                        "Select r.id_cliente, r.fechaAsignacion, r.estado, e.nombre as ejercicio, re.series, re.repeticiones " +
                        "from Rutina r " +
                        "inner join (select id_cliente, max(id_rutina) as id_rutina from Rutina group by id_cliente) ult " +
                        "        on ult.id_rutina = r.id_rutina " +
                        "left join RutinaEjercicio re on re.id_rutina = r.id_rutina " +
                        "left join Ejercicio e on e.id_ejercicio = re.id_ejercicio " +
                        "order by r.id_cliente";

                    Dictionary<int, string> rutinas = new Dictionary<int, string>();
                    using (SqlDataReader reader = new SqlCommand(queryRutinas, con).ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int idCli = Convert.ToInt32(reader["id_cliente"]);
                            if (!rutinas.ContainsKey(idCli))
                            {
                                rutinas[idCli] = "Rutina asignada el " +
                                    Convert.ToDateTime(reader["fechaAsignacion"]).ToString("dd/MM/yyyy") +
                                    " (" + reader["estado"] + ")";
                            }

                            if (reader["ejercicio"] != DBNull.Value)
                            {
                                string linea = "\n- " + reader["ejercicio"];
                                if (reader["series"] != DBNull.Value && reader["repeticiones"] != DBNull.Value)
                                {
                                    linea += ": " + reader["series"] + "x" + reader["repeticiones"];
                                }
                                rutinas[idCli] += linea;
                            }
                        }
                    }

                    foreach (ClienteBusqueda c in clientes)
                    {
                        if (rutinas.ContainsKey(c.Id)) c.DetallesRutina = rutinas[c.Id];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los clientes: " + ex.Message);
            }
        }

        private int SiguienteId(SqlConnection con, SqlTransaction tx, string tabla, string columna)
        {
            SqlCommand cmd = new SqlCommand(
                "Select isnull(max(" + columna + "), 0) + 1 from " + tabla + " with (updlock, holdlock)", con, tx);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            // se vuelve a leer la BD
            CargarClientes();
            dgResultados.ItemsSource = null;
            Filtrar();
        }

        private void BtnModificar_Cliente(object sender, RoutedEventArgs e)
        {
            if (dgResultados.SelectedItem is not ClienteBusqueda clienteSeleccionado)
            {
                MessageBox.Show("Selecciona primero un cliente de la tabla.");
                return;
            }

            Window ventanaPadre = Window.GetWindow(this);
            if (ventanaPadre != null)
            {
                ContentControl contenedor = ventanaPadre.FindName("ContenedorVistas") as ContentControl;
                if (contenedor != null)
                {
                    contenedor.Content = new ModificarCliente(clienteSeleccionado);
                }
            }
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
            MessageBoxResult confirmacion = MessageBox.Show(
                  $"¿Estás seguro de enviar a {clienteParaListaNegra.NombreCompleto} (ID: {clienteParaListaNegra.Id}) a la lista negra?",
                  "Confirmar lista negra",
                  MessageBoxButton.YesNo,
                  MessageBoxImage.Warning);

            if (confirmacion != MessageBoxResult.Yes)
            {
                return;
            }

            string motivo = txtMotivoLN.Text.Trim();
            string descPruebas = txtDescripcionPruebasLN.Text.Trim();

            // guardar en ListaNegra
            string motivoCompleto = motivo;
            if (descPruebas != "") motivoCompleto += "\nPruebas: " + descPruebas;
            DateTime fechaRegistro = dpFechaIngresoLN.SelectedDate ?? DateTime.Today;

            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            int idLista = SiguienteId(con, tx, "ListaNegra", "id_lista");
                            SqlCommand cmd = new SqlCommand(
                                "Insert into ListaNegra (id_lista, motivo, fechaRegistro, id_cliente) " +
                                "values (@id, @motivo, @fecha, @cli)", con, tx);
                            cmd.Parameters.AddWithValue("@id", idLista);
                            cmd.Parameters.AddWithValue("@motivo", motivoCompleto);
                            cmd.Parameters.AddWithValue("@fecha", fechaRegistro);
                            cmd.Parameters.AddWithValue("@cli", clienteParaListaNegra.Id);
                            cmd.ExecuteNonQuery();
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en Lista Negra: " + ex.Message);
                return;
            }

            MessageBox.Show("Cliente enviado a Lista Negra.");

            // el cliente ya no debe salir en la lista, se vuelve a leer la BD
            CargarClientes();
            dgResultados.ItemsSource = null;
            Filtrar();
            panelModalListaNegra.Visibility = Visibility.Collapsed;
        }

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
        public string IMC { get; set; } = string.Empty;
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