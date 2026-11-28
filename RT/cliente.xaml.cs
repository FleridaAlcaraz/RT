using System.Collections.Generic;
using System.Windows.Controls;

namespace RT
{
    public partial class cliente : UserControl
    {
        public cliente()
        {
            InitializeComponent();
            //aqui se muestran los clientes en el datagrid
            dgClientes.ItemsSource = new List<ClienteItem>
            {
                new ClienteItem { Id = 1, Nombre = "Alejandra Lopez Medina", Telefono = "6688112233", Vigencia = "No vigente" },
                new ClienteItem { Id = 2, Nombre = "Jesus Rodriguez Quiros", Telefono = "6684455667", Vigencia = "Vigente" }
            };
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