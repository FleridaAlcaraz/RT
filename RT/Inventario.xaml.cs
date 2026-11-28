using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace RT
{
    public partial class Inventario : UserControl
    {
        // datos de ejemplo
        string[] ids = { "001", "002", "003" };
        string[] nombres = { "Agua Purificada 1L", "Electrolit", "Proteina Whey" };
        double[] precios = { 20.00, 35.00, 800.00 };
        int[] existencias = { 50, 20, 8 };

        int indice = -1;

        public Inventario()
        {
            InitializeComponent();
            CargarTabla();
        }

        private void CargarTabla()
        {
            List<FilaProducto> lista = new List<FilaProducto>();
            // ense;amos toda la lista en la tabla
            for (int i = 0; i < ids.Length; i++)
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
            // actualicen aca todo
            CargarTabla();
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