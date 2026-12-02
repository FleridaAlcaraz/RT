using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class cliente : UserControl
    {
        public cliente()
        {
            InitializeComponent();
            // se recarga cada vez que se muestra la pantalla, asi aparecen los clientes nuevos
            Loaded += (s, e) => CargarClientes();
        }

        //aqui se muestran los clientes en el datagrid
        private void CargarClientes()
        {
            List<ClienteItem> lista = new List<ClienteItem>();

            // Vigente = tiene una membresia activa cuyo periodo incluye el momento actual
            string query =
                "Select c.id_cliente, u.nombre, u.telefono, " +
                "  case when exists (select 1 from Membresia m " +
                "                    where m.id_cliente = c.id_cliente and m.estado = 'Activa' " +
                "                      and m.fechaInicio <= GETDATE() and m.fechaVencimiento > GETDATE()) " +
                "       then 'Vigente' else 'No vigente' end as vigencia " +
                "from Cliente c inner join Usuario u on u.id_usuario = c.id_usuario " +
                "order by c.id_cliente";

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
                            ClienteItem item = new ClienteItem();
                            item.Id = Convert.ToInt32(reader["id_cliente"]);
                            item.Nombre = reader["nombre"].ToString();
                            item.Telefono = reader["telefono"].ToString();
                            item.Vigencia = reader["vigencia"].ToString();
                            lista.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los clientes: " + ex.Message);
                return;
            }

            dgClientes.ItemsSource = lista;
        }
    }

    public class ClienteItem
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Vigencia { get; set; } = string.Empty;
    }
}