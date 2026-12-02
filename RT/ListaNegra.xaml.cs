using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class ListaNegra : UserControl
    {
        // Los datos se llenan desde la BD
        List<int> ids = new List<int>();
        List<string> nombres = new List<string>();
        List<string> telefonos = new List<string>();
        List<string> fechasIngreso = new List<string>();
        List<string> fechasBloqueo = new List<string>();
        List<string> motivos = new List<string>();
        List<string> pruebas = new List<string>();

        public ListaNegra()
        {
            InitializeComponent();
            CargarDatos();
            CargarTabla();
        }

        // lee la lista negra de la BD
        private void CargarDatos()
        {
            ids.Clear();
            nombres.Clear();
            telefonos.Clear();
            fechasIngreso.Clear();
            fechasBloqueo.Clear();
            motivos.Clear();
            pruebas.Clear();

            // ListaNegra solo tiene motivo y fechaRegistro, asi que la fecha de ingreso y la de
            // bloqueo salen de fechaRegistro. Las pruebas se guardan al final del motivo
            // como "\nPruebas: ..." (asi las guarda el modulo de busqueda).
            const string marcaPruebas = "\nPruebas: ";

            string query =
                "Select l.id_cliente, u.nombre, u.telefono, l.fechaRegistro, l.motivo " +
                "from ListaNegra l " +
                "inner join Cliente c on c.id_cliente = l.id_cliente " +
                "inner join Usuario u on u.id_usuario = c.id_usuario " +
                "order by l.fechaRegistro desc, l.id_lista desc";

            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(query, con);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string fecha = Convert.ToDateTime(reader["fechaRegistro"]).ToString("dd/MM/yyyy");
                            string textoMotivo = reader["motivo"].ToString();
                            string textoPruebas = "Sin pruebas registradas";

                            int pos = textoMotivo.IndexOf(marcaPruebas, StringComparison.Ordinal);
                            if (pos >= 0)
                            {
                                string desc = textoMotivo.Substring(pos + marcaPruebas.Length).Trim();
                                if (desc != "") textoPruebas = desc;
                                textoMotivo = textoMotivo.Substring(0, pos).Trim();
                            }

                            ids.Add(Convert.ToInt32(reader["id_cliente"]));
                            nombres.Add(reader["nombre"].ToString());
                            telefonos.Add(reader["telefono"].ToString());
                            fechasIngreso.Add(fecha);
                            fechasBloqueo.Add(fecha);
                            motivos.Add(textoMotivo);
                            pruebas.Add(textoPruebas);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista negra: " + ex.Message);
            }
        }

        // llena la tabla
        private void CargarTabla()
        {
            List<FilaListaNegra> filas = new List<FilaListaNegra>();

            for (int i = 0; i < ids.Count; i++)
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

        private void BtnEliminarListaNegra_Click(object sender, RoutedEventArgs e)
        {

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