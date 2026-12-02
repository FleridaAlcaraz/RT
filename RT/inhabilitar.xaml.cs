using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class inhabilitar : UserControl
    {
        // datos del cliente encontrado en la BD
        List<int> ids = new List<int>();
        List<string> nombres = new List<string>();
        List<string> edades = new List<string>();
        List<string> telefonos = new List<string>();
        List<string> emergencias = new List<string>();
        List<string> tutores = new List<string>();

        int indiceActual = -1;

        // texto de ejemplo
        private const string TextoBuscarCliente = "Ingresa nombre o ID del cliente...";

        public inhabilitar()
        {
            InitializeComponent();
        }

        // al hacer clic en el campo se vacia el texto de ejemplo
        private void TxtBuscarCliente_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBuscarCliente.Text == TextoBuscarCliente)
            {
                txtBuscarCliente.Text = "";
            }
        }

        // si lo dejas vacio, vuelve el texto de ejemplo
        private void TxtBuscarCliente_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarCliente.Text))
            {
                txtBuscarCliente.Text = TextoBuscarCliente;
            }
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            // busca en la BD solo entre clientes no inhabilitados
            string texto = txtBuscarCliente.Text.Trim();
            indiceActual = -1;

            if (texto == "" || texto == TextoBuscarCliente)
            {
                MessageBox.Show("Escribe el nombre o el ID del cliente.");
                return;
            }

            bool esId = int.TryParse(texto, out int idBuscado);
            if (!esId) idBuscado = -1;
            string patron = "%" + texto.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

            ids.Clear();
            nombres.Clear();
            edades.Clear();
            telefonos.Clear();
            emergencias.Clear();
            tutores.Clear();

            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "Select top 1 c.id_cliente, u.nombre, c.edad, u.telefono, c.contactoEmergencia, c.tutorLegal " +
                        "from Cliente c inner join Usuario u on u.id_usuario = c.id_usuario " +
                        "where u.activo = 1 and (c.id_cliente = @id or u.nombre like @nombre) " +
                        "order by c.id_cliente", con);
                    cmd.Parameters.AddWithValue("@id", idBuscado);
                    cmd.Parameters.AddWithValue("@nombre", patron);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string emergencia = reader["contactoEmergencia"].ToString().Trim();
                            string tutor = reader["tutorLegal"].ToString().Trim();

                            ids.Add(Convert.ToInt32(reader["id_cliente"]));
                            nombres.Add(reader["nombre"].ToString());
                            edades.Add(reader["edad"] + " años");
                            telefonos.Add(reader["telefono"].ToString());
                            emergencias.Add(emergencia == "" ? "N/A" : emergencia);
                            tutores.Add(tutor == "" ? "N/A" : tutor);
                            indiceActual = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar el cliente: " + ex.Message);
                return;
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

        // Elimina al cliente de la base de datos (acción permanente)
        private void BtnConfirmarInhabilitar_Click(object sender, RoutedEventArgs e)
        {
            if (indiceActual == -1) return;

            if (MessageBox.Show("Esto elimina al cliente " + nombres[indiceActual] + " de la base de datos y no se puede deshacer. ¿Continuar?",
                "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            int idCliente = ids[indiceActual];

            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            SqlCommand usu = new SqlCommand("Select id_usuario from Cliente where id_cliente = @id", con, tx);
                            usu.Parameters.AddWithValue("@id", idCliente);
                            object idUsuario = usu.ExecuteScalar();
                            if (idUsuario == null)
                            {
                                tx.Rollback();
                                MessageBox.Show("El cliente ya no existe.");
                                panelModalInhabilitar.Visibility = Visibility.Collapsed;
                                indiceActual = -1;
                                return;
                            }

                            // los ingresos y ventas se conservan (historial de caja), solo se desligan del cliente
                            Ejecutar(con, tx, "Update Ingresos set id_membresia = NULL where id_membresia in (Select id_membresia from Membresia where id_cliente = @id)", idCliente);
                            Ejecutar(con, tx, "Update Ingresos set id_pago = NULL where id_pago in (Select id_pago from Pago where id_cliente = @id)", idCliente);
                            Ejecutar(con, tx, "Update Venta set id_cliente = NULL where id_cliente = @id", idCliente);

                            // datos que dependen del cliente
                            Ejecutar(con, tx, "Delete from RutinaEjercicio where id_rutina in (Select id_rutina from Rutina where id_cliente = @id)", idCliente);
                            Ejecutar(con, tx, "Delete from Rutina where id_cliente = @id", idCliente);
                            Ejecutar(con, tx, "Delete from Reserva where id_cliente = @id", idCliente);
                            Ejecutar(con, tx, "Delete from Notificacion where id_cliente = @id", idCliente);
                            Ejecutar(con, tx, "Delete from ListaNegra where id_cliente = @id", idCliente);
                            Ejecutar(con, tx, "Delete from ExpedienteClinico where id_cliente = @id", idCliente);
                            Ejecutar(con, tx, "Delete from Pago where id_cliente = @id", idCliente);
                            Ejecutar(con, tx, "Delete from Membresia where id_cliente = @id", idCliente);
                            Ejecutar(con, tx, "Delete from Cliente where id_cliente = @id", idCliente);

                            // el Usuario se borra solo si no es tambien administrador ni recepcionista
                            SqlCommand borrarUsu = new SqlCommand(
                                "Delete from Usuario where id_usuario = @u " +
                                "and not exists (Select 1 from Administrador where id_usuario = @u) " +
                                "and not exists (Select 1 from Recepcionista where id_usuario = @u)", con, tx);
                            borrarUsu.Parameters.AddWithValue("@u", Convert.ToInt32(idUsuario));
                            borrarUsu.ExecuteNonQuery();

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
                MessageBox.Show("Error al eliminar al cliente: " + ex.Message);
                return;
            }

            MessageBox.Show("Cliente eliminado de la base de datos.");
            panelModalInhabilitar.Visibility = Visibility.Collapsed;
            indiceActual = -1;
        }

        // ejecuta una instruccion que usa @id
        private void Ejecutar(SqlConnection con, SqlTransaction tx, string sql, int id)
        {
            SqlCommand cmd = new SqlCommand(sql, con, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}