using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class AsignarRutina : UserControl
    {
        // Ejercicios cargados de la tabla Ejercicio (mismo índice en todas las listas)
        List<int> idsEjercicio = new List<int>();
        List<string> musculos = new List<string>();
        List<string> ejercicios = new List<string>();
        List<bool> enRutina = new List<bool>();

        List<ItemEjercicio> rutina = new List<ItemEjercicio>();

        int idClienteActual = 0;   // cliente al que se le asigna la rutina

        public AsignarRutina()
        {
            InitializeComponent();
            // estos botones no tienen Click en el XAML, se conectan aqui
            btnBuscarCliente.Click += BtnBuscarCliente_Click;
            btnGuardarRutina.Click += BtnGuardarRutina_Click;
            CargarEjercicios();
            RefrescarListas();
        }

        // Carga los ejercicios desde la BD
        private void CargarEjercicios()
        {
            idsEjercicio.Clear();
            musculos.Clear();
            ejercicios.Clear();
            enRutina.Clear();
            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "Select id_ejercicio, nombre, grupoMuscular from Ejercicio order by nombre", con);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            idsEjercicio.Add(Convert.ToInt32(r["id_ejercicio"]));
                            ejercicios.Add(r["nombre"].ToString());
                            musculos.Add(r["grupoMuscular"].ToString());
                            enRutina.Add(false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los ejercicios: " + ex.Message);
            }
        }

        // Busca el cliente por ID o por nombre
        private void BtnBuscarCliente_Click(object sender, RoutedEventArgs e)
        {
            string texto = txtBuscarCliente.Text.Trim();
            if (texto == "" || texto == "Ingresa nombre o ID del cliente...")
            {
                MessageBox.Show("Escribe el nombre o ID del cliente.");
                return;
            }

            int id = 0;
            string nombre = "";
            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    SqlCommand cmd;
                    if (int.TryParse(texto, out int idBuscado))
                    {
                        cmd = new SqlCommand(
                            "Select top 1 c.id_cliente, u.nombre from Cliente c " +
                            "inner join Usuario u on u.id_usuario = c.id_usuario where c.id_cliente = @id", con);
                        cmd.Parameters.AddWithValue("@id", idBuscado);
                    }
                    else
                    {
                        cmd = new SqlCommand(
                            "Select top 1 c.id_cliente, u.nombre from Cliente c " +
                            "inner join Usuario u on u.id_usuario = c.id_usuario " +
                            "where u.nombre like '%' + @n + '%' order by u.nombre", con);
                        cmd.Parameters.AddWithValue("@n", texto);
                    }

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            id = Convert.ToInt32(r["id_cliente"]);
                            nombre = r["nombre"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar el cliente: " + ex.Message);
                return;
            }

            if (id == 0)
            {
                MessageBox.Show("No se encontró el cliente.");
                panelFormularioRutina.Visibility = Visibility.Collapsed;
                idClienteActual = 0;
                return;
            }

            // si cambió de cliente, se empieza una rutina nueva
            if (id != idClienteActual)
            {
                rutina.Clear();
                for (int i = 0; i < enRutina.Count; i++) enRutina[i] = false;
                RefrescarListas();
            }

            idClienteActual = id;
            lblClienteNombre.Text = " " + nombre + " (ID: " + id + ")";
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
            nuevo.Repeticiones = "12";
            nuevo.DetalleEjercicio = "";

            rutina.Add(nuevo);
            RefrescarListas();
        }
        int cantidad = 1; //variable para saber el numero de circuitos por rutina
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

            for (int i = 0; i < ejercicios.Count; i++)
            {
                if (enRutina[i] == true) continue;

                bool mostrar = false;
                if (musculos[i] == "Pecho" && chkPecho.IsChecked == true) mostrar = true;
                if (musculos[i] == "Pierna" && chkPierna.IsChecked == true) mostrar = true;
                if (musculos[i] == "Espalda" && chkEspalda.IsChecked == true) mostrar = true;
                if (musculos[i] == "Brazo" && chkBrazos.IsChecked == true) mostrar = true;
                if (musculos[i] == "Hombro" && chkHombros.IsChecked == true) mostrar = true;

                if (mostrar)
                {
                    ItemEjercicio item = new ItemEjercicio();
                    item.Indice = i;
                    item.Musculo = musculos[i];
                    item.NombreEjercicio = ejercicios[i];
                    item.Repeticiones = "12";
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

        // Guarda la rutina en Rutina y cada ejercicio en RutinaEjercicio
        private void BtnGuardarRutina_Click(object sender, RoutedEventArgs e)
        {
            if (idClienteActual == 0)
            {
                MessageBox.Show("Primero busca un cliente.");
                return;
            }
            if (rutina.Count == 0)
            {
                MessageBox.Show("Añade al menos un ejercicio a la rutina.");
                return;
            }

            // cada ejercicio necesita repeticiones validas
            List<int> repsEjercicio = new List<int>();
            foreach (ItemEjercicio item in rutina)
            {
                if (!int.TryParse(item.Repeticiones, out int rep) || rep <= 0)
                {
                    MessageBox.Show("Escribe repeticiones validas en " + item.NombreEjercicio + ".");
                    return;
                }
                repsEjercicio.Add(rep);
            }

            // las series de cada ejercicio son los circuitos de la rutina
            int circuitos = int.TryParse(txtCircuito.Text, out int c) && c > 0 ? c : 1;

            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            // Rutina.id_admin es obligatorio: se usa el primer administrador registrado
                            SqlCommand adm = new SqlCommand("Select top 1 id_admin from Administrador order by id_admin", con, tx);
                            object idAdmin = adm.ExecuteScalar();
                            if (idAdmin == null)
                            {
                                tx.Rollback();
                                MessageBox.Show("No hay administradores registrados para asignar la rutina.");
                                return;
                            }

                            int idRutina = SiguienteId(con, tx, "Rutina", "id_rutina");
                            SqlCommand rut = new SqlCommand(
                                "Insert into Rutina (id_rutina, fechaAsignacion, estado, id_cliente, id_admin) " +
                                "values (@id, @fecha, 'Activa', @cli, @adm)", con, tx);
                            rut.Parameters.AddWithValue("@id", idRutina);
                            rut.Parameters.AddWithValue("@fecha", DateTime.Today);
                            rut.Parameters.AddWithValue("@cli", idClienteActual);
                            rut.Parameters.AddWithValue("@adm", Convert.ToInt32(idAdmin));
                            rut.ExecuteNonQuery();

                            for (int i = 0; i < rutina.Count; i++)
                            {
                                SqlCommand det = new SqlCommand(
                                    "Insert into RutinaEjercicio (series, repeticiones, id_rutina, id_ejercicio) " +
                                    "values (@series, @reps, @rut, @ej)", con, tx);
                                det.Parameters.AddWithValue("@series", circuitos);
                                det.Parameters.AddWithValue("@reps", repsEjercicio[i]);
                                det.Parameters.AddWithValue("@rut", idRutina);
                                det.Parameters.AddWithValue("@ej", idsEjercicio[rutina[i].Indice]);
                                det.ExecuteNonQuery();
                            }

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
                MessageBox.Show("Error al guardar la rutina: " + ex.Message);
                return;
            }

            // limpia la rutina para empezar otra
            rutina.Clear();
            for (int i = 0; i < enRutina.Count; i++) enRutina[i] = false;
            RefrescarListas();
            MessageBox.Show("Rutina guardada.");
        }

        private int SiguienteId(SqlConnection con, SqlTransaction tx, string tabla, string columna)
        {
            SqlCommand cmd = new SqlCommand(
                "Select isnull(max(" + columna + "), 0) + 1 from " + tabla + " with (updlock, holdlock)", con, tx);
            return Convert.ToInt32(cmd.ExecuteScalar());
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