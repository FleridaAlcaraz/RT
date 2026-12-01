using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media.Animation;

namespace RT
{
    public partial class Inventario : UserControl
    {
        string query = "Select id_producto, nombre, stock, precio from Producto order by id_producto";

        List<string> ids = new List<string>();
        List<string> nombres = new List<string>();
        List<double> precios = new List<double>();
        List<int> existencias = new List<int>();
        int indice = -1;


        public void CargarDatos()
        {
            ids.Clear();
            nombres.Clear();
            precios.Clear();
            existencias.Clear();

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
                            ids.Add(reader["id_producto"].ToString());
                            nombres.Add(reader["nombre"].ToString());
                            existencias.Add(Convert.ToInt32(reader["stock"]));
                            precios.Add(Convert.ToDouble(reader["precio"]));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }

        public Inventario()
        {
            InitializeComponent();
            CargarDatos();
            CargarTabla();
        }

        private void CargarTabla()
        {
            List<FilaProducto> lista = new List<FilaProducto>();
            // ense;amos toda la lista en la tabla
            for (int i = 0; i < ids.Count; i++)
            {
                FilaProducto fila = new FilaProducto();
                fila.Indice = i;
                fila.Id = ids[i];
                fila.Nombre = nombres[i];
                fila.PrecioTexto = "$" + precios[i].ToString("0.00");
                fila.ExistenciaTexto = existencias[i] + " pzas";
                lista.Add(fila);
            }

            icProductos.ItemsSource = lista;
        }

        //aqui no le tienen que mover a nada
        private void FilaProducto_Click(object sender, RoutedEventArgs e)
        {
            // es que cuando le damos clic a una fila en especifica se rellenan
            // los datos de abajo
            // es lo que hace esta cosa
            Button btn = (Button)sender;
            if (btn.Tag == null) return;
            //guardamos el indice de la tabla
            indice = (int)btn.Tag;
            txtId.Text = ids[indice];
            txtNombre.Text = nombres[indice];
            txtPrecio.Text = precios[indice].ToString("0.00");
            txtExistencia.Text = existencias[indice].ToString();
        }

        private void BtnGuardarCambios_Click(object sender, RoutedEventArgs e)
        {
            if (indice < 0)
            {
                MessageBox.Show("Selecciona primero un producto de la tabla.");
                return;
            }

            // validacion de los datos capturados
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                !double.TryParse(txtPrecio.Text, out double precio) ||
                !int.TryParse(txtExistencia.Text, out int stock))
            {
                MessageBox.Show("Revisa los datos: el nombre no puede ir vacio, el precio y la existencia deben ser numeros.");
                return;
            }

            // actualicen aca todo
            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "Update Producto set nombre = @nombre, stock = @stock, precio = @precio where id_producto = @id", con);
                    cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    // usamos el id del producto seleccionado, no el del cuadro de texto,
                    // para no modificar otra fila si alguien edita el ID
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(ids[indice]));
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("No se encontro el producto en la base de datos.");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
                return;
            }

            // se vuelve a leer la BD y se actualiza
            CargarDatos();
            CargarTabla();
            if (indice >= ids.Count) indice = -1;
            MessageBox.Show("Cambios guardados.");
        }
    }

    public class FilaProducto
    {
        public int Indice { get; set; }
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string PrecioTexto { get; set; } = "";
        public string ExistenciaTexto { get; set; } = "";
    }
}