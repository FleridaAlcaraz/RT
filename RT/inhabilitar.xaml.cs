using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class inhabilitar : UserControl
    {
        // datos de prueba de CLIENTES NO INHABILITADOS
        int[] ids = { 1, 2 };
        string[] nombres = { "Alejandra Lopez Medina", "Jesus Rodriguez Quiros" };
        string[] edades = { "22 años", "24 años" };
        string[] telefonos = { "6684455667", "6688112233" };
        string[] emergencias = { "Papá - 6682222222", "Mamá - 6681111111" };
        string[] tutores = { "N/A", "N/A" };

        int indiceActual = -1;

        public inhabilitar()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            // actualicen aca todo (buscar cliente en BD)
            string texto = txtBuscarCliente.Text.Trim().ToLower();
            indiceActual = -1;

            for (int i = 0; i < ids.Length; i++)
            {
                if (ids[i].ToString() == texto || nombres[i].ToLower().Contains(texto))
                {
                    indiceActual = i;
                    break;
                }
            }

            if (indiceActual != -1)
            {
                MostrarModalCliente(indiceActual);
            }
            else
            {
                MessageBox.Show("No se encontró el cliente.");
            }
        }

        // ABRE Y CIERRA EL MODAL ASI QUE NO LE MUEVAN
        private void MostrarModalCliente(int idx)
        {
            runIdCliente.Text = ids[idx].ToString();
            runNombre.Text = nombres[idx];
            runEdad.Text = edades[idx];
            runTelefono.Text = telefonos[idx];
            runEmergencia.Text = emergencias[idx];
            runTutor.Text = tutores[idx];
            panelModalInhabilitar.Visibility = Visibility.Visible;
        }

        private void BtnCerrarModal_Click(object sender, RoutedEventArgs e)
        {
            panelModalInhabilitar.Visibility = Visibility.Collapsed;
        }

        private void BtnConfirmarInhabilitar_Click(object sender, RoutedEventArgs e)
        {
            // actualicen aca todo (inhabilitar cliente en BD)
            if (indiceActual != -1)
            {
                MessageBox.Show("Cliente inhabilitado de las instalaciones.");
                panelModalInhabilitar.Visibility = Visibility.Collapsed;
            }
        }
    }
}