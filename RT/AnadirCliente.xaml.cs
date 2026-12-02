using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using static System.Net.Mime.MediaTypeNames;

namespace RT
{
    public partial class AnadirCliente : UserControl
    {
        // Uso la clase que ya tenia en buscar para ahorrar codigo
        public static List<ClienteBusqueda> clientesRegistrados = new List<ClienteBusqueda>();
        int siguienteId = 3;

        public AnadirCliente()
        {
            InitializeComponent();
            // Es de dise;o, para meter la fecha de hoy
            dpFechaInicio.SelectedDate = DateTime.Today;
        }

        // Se supone, que si ingresas el peso yyyy la estatura te pone ya solo el imc
        // no lo probe como tal okay? no puedo compilar por la bd
        private void DatosBiometricos_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtImc == null) return;

            bool pesoOk = double.TryParse(
                txtPeso.Text.Trim(),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.CurrentCulture,
                out double peso);

            bool estaturaOk = double.TryParse(
                txtEstatura.Text.Trim(),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.CurrentCulture,
                out double estatura);

            if (pesoOk && estaturaOk && peso > 0 && estatura > 0)
            {
                if (estatura > 3)
                {
                    estatura /= 100.0;
                }

                double imc = peso / (estatura * estatura);
                txtImc.Text = imc.ToString("0.00");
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
        private void BtnGuardarCliente_Click(object sender, RoutedEventArgs e)
        {
            // recogemos los datos del form
            string nombre = txtNombreCompleto.Text.Trim();
            string edadTexto = txtEdad.Text.Trim();
            string tutor = txtTutor.Text.Trim();
            //valida el nombre
            if (nombre == "")
            {
                MessageBox.Show("Escribe el nombre completo del cliente.");
                return;
            }

            int edad = 0;
            //si es un numero valido, pues si agarra
            int.TryParse(edadTexto, out edad);
            if (!int.TryParse(edadTexto, out edad) || edad <= 0 || edad > 120)
            {
                MessageBox.Show("Edad no valida");
                return;
            }
            if (edad > 0 && edad < 18 && tutor == "")
            {
                MessageBox.Show("Escribe el nombre del tutor para el menor de edad.");
                return;
            }

            // validacion de longitudes segun la BD
            string telefono = txtTelefono.Text.Trim();
            string emergencia = txtEmergencia.Text.Trim();
            if (nombre.Length > 120 || tutor.Length > 120 || emergencia.Length > 120 || telefono.Length > 20)
            {
                MessageBox.Show("Revisa los textos: nombre, tutor y contacto de emergencia maximo 120 caracteres; telefono maximo 20.");
                return;
            }

           
            // Se calcula aqui mismo (no se lee del cuadro de texto) para evitar problemas de formato.
            if (!double.TryParse(txtPeso.Text.Trim(), out double peso) || peso <= 0 ||
                !double.TryParse(txtEstatura.Text.Trim(), out double estatura) || estatura <= 0 || estatura > 3)
            {
                MessageBox.Show("Escribe un peso (kg) y una estatura (en metros, por ejemplo 1.70) validos.");
                return;
            }
            decimal imc = Math.Round((decimal)(peso / (estatura * estatura)), 2);

            // guardar el cliente 
            int idCliente = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            int idUsuario = SiguienteId(con, tx, "Usuario", "id_usuario");
                            SqlCommand usr = new SqlCommand(
                                "Insert into Usuario (id_usuario, nombre, email, telefono, fechaRegistro, activo, rol) " +
                                "values (@id, @nombre, '', @tel, @fecha, 1, 'Cliente')", con, tx);
                            usr.Parameters.AddWithValue("@id", idUsuario);
                            usr.Parameters.AddWithValue("@nombre", nombre);
                            usr.Parameters.AddWithValue("@tel", telefono);
                            usr.Parameters.AddWithValue("@fecha", DateTime.Today);
                            usr.ExecuteNonQuery();

                            idCliente = SiguienteId(con, tx, "Cliente", "id_cliente");
                            SqlCommand cli = new SqlCommand(
                                "Insert into Cliente (id_cliente, edad, estadoMembresia, ultimoAcceso, contactoEmergencia, tutorLegal, IMC, id_usuario) " +
                                "values (@id, @edad, 'Inactiva', GETDATE(), @emer, @tutor, @imc, @usr)", con, tx);
                            cli.Parameters.AddWithValue("@id", idCliente);
                            cli.Parameters.AddWithValue("@edad", edad);
                            cli.Parameters.AddWithValue("@emer", emergencia);
                            cli.Parameters.AddWithValue("@tutor", tutor);   // vacio si es mayor de edad
                            cli.Parameters.AddWithValue("@imc", imc);
                            cli.Parameters.AddWithValue("@usr", idUsuario);
                            cli.ExecuteNonQuery();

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
                MessageBox.Show("Error al guardar el cliente: " + ex.Message);
                return;
            }

            MessageBox.Show("Cliente guardado con éxito. ID de cliente: " + idCliente);
            txtEdad.Text = "";   // tambien oculta y limpia el panel del tutor
            txtNombreCompleto.Text = "";
            txtTelefono.Text = "";
            cmbTipoMembresia.SelectedIndex = 2;
            dpFechaInicio.SelectedDate = DateTime.Today;
            txtPeso.Text = "";
            txtEstatura.Text = "";
            txtImc.Text = "";
            txtEmergencia.Text = "";
            
        }

        private int SiguienteId(SqlConnection con, SqlTransaction tx, string tabla, string columna)
        {
            SqlCommand cmd = new SqlCommand(
                "Select isnull(max(" + columna + "), 0) + 1 from " + tabla + " with (updlock, holdlock)", con, tx);
            return Convert.ToInt32(cmd.ExecuteScalar());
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
            
        }
    }
}