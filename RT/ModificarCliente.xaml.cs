using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace RT
{
    /// <summary>
    /// Lógica de interacción para ModificarCliente.xaml
    /// </summary>
    public partial class ModificarCliente : UserControl
    {
        private readonly int idCliente;
        public ModificarCliente(ClienteBusqueda cliente)
        {
            InitializeComponent();
            idCliente = cliente.Id;
            btnGuardarCliente.Click += BtnGuardarCliente_Click;

            string nombreCompleto = "";
            string telefono = "";
            string Edad = "";
            string tutor = "";
            string tipoMembresia = "";
            string fechaInicio = "";
            string imc = "";
            string emergencia = "";
            string notas = "";

            // Consulta los datos del cliente 
            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "Select u.nombre, u.telefono, c.edad, c.tutorLegal, c.IMC, c.contactoEmergencia " +
                        "from Cliente c inner join Usuario u on u.id_usuario = c.id_usuario " +
                        "where c.id_cliente = @id", con);
                    cmd.Parameters.AddWithValue("@id", idCliente);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            nombreCompleto = r["nombre"].ToString();
                            telefono = r["telefono"].ToString();
                            Edad = r["edad"].ToString();
                            tutor = r["tutorLegal"].ToString();
                            imc = Convert.ToDecimal(r["IMC"]).ToString("0.0");
                            emergencia = r["contactoEmergencia"].ToString();
                        }
                    }

                    // Última membresía del cliente
                    SqlCommand mem = new SqlCommand(
                        "Select top 1 tipo, fechaInicio from Membresia where id_cliente = @id " +
                        "order by fechaInicio desc, id_membresia desc", con);
                    mem.Parameters.AddWithValue("@id", idCliente);
                    using (SqlDataReader r = mem.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            tipoMembresia = r["tipo"].ToString();
                            fechaInicio = Convert.ToDateTime(r["fechaInicio"]).ToString("yyyy-MM-dd");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el cliente: " + ex.Message);
            }

            txtNombreCompleto.Text = nombreCompleto;
            txtTelefono.Text = telefono;
            txtEdad.Text = Edad;
            txtTutor.Text = tutor;
            // El combo tiene ComboBoxItem, se selecciona por su contenido
            foreach (ComboBoxItem item in cmbTipoMembresia.Items)
            {
                if (item.Content.ToString() == tipoMembresia) cmbTipoMembresia.SelectedItem = item;
            }
            dpFechaInicio.SelectedDate = fechaInicio == "" ? DateTime.Today : DateTime.Parse(fechaInicio);
            txtImc.Text = imc;
            txtEmergencia.Text = emergencia;
            txtNotas.Text = notas;
        }
        private void DatosBiometricos_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtImc == null) return;
            // checamos que metieron datos correctos a la bd
            bool pesoOk = double.TryParse(txtPeso.Text.Trim(), out double peso);
            bool estaturaOk = double.TryParse(txtEstatura.Text.Trim(), out double estatura);

            //si confirmamos que todo esta bien
            if (pesoOk && estaturaOk && peso > 0 && estatura > 0)
            {
                //calculamos el IMC y lo insertamos en el campo de texto
                double imc = peso / (estatura * estatura);
                txtImc.Text = imc.ToString("0.0");
            }
            else
            {
                txtImc.Text = "";
            }
        }

        //Si se ingresa una edad menor de edad, te pide lo  que es un tutor
        private void TxtEdad_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (panelMenorEdad == null) return;
            bool esNumero = int.TryParse(txtEdad.Text.Trim(), out int edad);
            if (esNumero && edad > 0 && edad < 18)
            {
                panelMenorEdad.Visibility = Visibility.Visible;
            }
            else
            {
                panelMenorEdad.Visibility = Visibility.Collapsed;
                txtTutor.Text = "";
            }
        }
        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            // Limpia los campos, lo normal
            txtNombreCompleto.Text = "";
            txtTelefono.Text = "";
            cmbTipoMembresia.SelectedIndex = 2;
            dpFechaInicio.SelectedDate = DateTime.Today;
            txtPeso.Text = "";
            txtEstatura.Text = "";
            txtImc.Text = "";
            txtEmergencia.Text = "";
            txtNotas.Text = "";
        }

        // Guarda los cambios en Usuario, Cliente y la última Membresia
        private void BtnGuardarCliente_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text))
            {
                MessageBox.Show("Escribe el nombre del cliente.");
                return;
            }
            if (!int.TryParse(txtEdad.Text.Trim(), out int edad) || edad <= 0)
            {
                MessageBox.Show("Escribe una edad valida.");
                return;
            }
            if (dpFechaInicio.SelectedDate == null || cmbTipoMembresia.SelectedItem == null)
            {
                MessageBox.Show("Elige el tipo de membresía y la fecha de inicio.");
                return;
            }

            decimal.TryParse(txtImc.Text, out decimal imc);
            string tipo = ((ComboBoxItem)cmbTipoMembresia.SelectedItem).Content.ToString();
            DateTime ini = dpFechaInicio.SelectedDate.Value;

            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            // nombre y teléfono viven en Usuario
                            SqlCommand usu = new SqlCommand(
                                "Update Usuario set nombre = @nombre, telefono = @tel " +
                                "where id_usuario = (Select id_usuario from Cliente where id_cliente = @id)", con, tx);
                            usu.Parameters.AddWithValue("@nombre", txtNombreCompleto.Text.Trim());
                            usu.Parameters.AddWithValue("@tel", txtTelefono.Text.Trim());
                            usu.Parameters.AddWithValue("@id", idCliente);
                            usu.ExecuteNonQuery();

                            SqlCommand cli = new SqlCommand(
                                "Update Cliente set edad = @edad, tutorLegal = @tutor, IMC = @imc, " +
                                "contactoEmergencia = @emerg where id_cliente = @id", con, tx);
                            cli.Parameters.AddWithValue("@edad", edad);
                            cli.Parameters.AddWithValue("@tutor", txtTutor.Text.Trim());
                            cli.Parameters.AddWithValue("@imc", imc);
                            cli.Parameters.AddWithValue("@emerg", txtEmergencia.Text.Trim());
                            cli.Parameters.AddWithValue("@id", idCliente);
                            cli.ExecuteNonQuery();

                            // última membresía del cliente
                            SqlCommand mem = new SqlCommand(
                                "Update Membresia set tipo = @tipo, fechaInicio = @ini, fechaVencimiento = @ven " +
                                "where id_membresia = (Select top 1 id_membresia from Membresia where id_cliente = @id " +
                                "order by fechaInicio desc, id_membresia desc)", con, tx);
                            mem.Parameters.AddWithValue("@tipo", tipo);
                            mem.Parameters.AddWithValue("@ini", ini);
                            mem.Parameters.AddWithValue("@ven", CalcularVencimiento(tipo, ini));
                            mem.Parameters.AddWithValue("@id", idCliente);
                            mem.ExecuteNonQuery();

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
                MessageBox.Show("Cliente actualizado con éxito.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el cliente: " + ex.Message);
            }
        }

        private DateTime CalcularVencimiento(string tipo, DateTime inic)
        {
            if (tipo == "Día") return inic.AddDays(1);
            if (tipo == "Semana") return inic.AddDays(7);
            return inic.AddMonths(1);
        }
    }
}