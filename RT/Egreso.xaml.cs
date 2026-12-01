using Microsoft.Data.SqlClient;
using System;
using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class Egreso : UserControl
    {
        public Egreso()
        {
            InitializeComponent();
        }

        private void BtnRegistrarEgreso_Click(object sender, RoutedEventArgs e)
        {
            string tipo = "Servicios";

            if (rbInsumos.IsChecked == true)
            {
                tipo = "Insumos";
            }
            else if (rbMantenimiento.IsChecked == true)
            {
                tipo = "Mantenimiento";
            }

            // Validaciones 
            string nombre = txtNombreEgreso.Text.Trim();
            if (nombre.Length == 0)
            {
                MessageBox.Show("Escribe el nombre del egreso.");
                return;
            }
            if (nombre.Length > 30)
            {
                MessageBox.Show("El nombre no puede tener mas de 30 caracteres.");
                return;
            }
            if (!decimal.TryParse(txtMontoEgreso.Text.Trim(), out decimal monto) || monto <= 0 || monto > 99999999.99m)
            {
                MessageBox.Show("Escribe un monto valido.");
                return;
            }

            // Guardar el egreso en la BD
            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            int idEgreso = SiguienteId(con, tx, "Egreso", "id_egreso");
                            SqlCommand cmd = new SqlCommand(
                                "Insert into Egreso (id_egreso, nombre, fecha, tipo, monto) " +
                                "values (@id, @nombre, @fecha, @tipo, @monto)", con, tx);
                            cmd.Parameters.AddWithValue("@id", idEgreso);
                            cmd.Parameters.AddWithValue("@nombre", nombre);
                            // fecha y hora sin segundos ni milisegundos
                            DateTime ahora = DateTime.Now;
                            DateTime fecha = new DateTime(ahora.Year, ahora.Month, ahora.Day, ahora.Hour, ahora.Minute, 0);
                            cmd.Parameters.AddWithValue("@fecha", fecha);
                            cmd.Parameters.AddWithValue("@tipo", tipo);
                            cmd.Parameters.AddWithValue("@monto", monto);
                            cmd.ExecuteNonQuery();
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
                MessageBox.Show("Error al registrar el egreso: " + ex.Message);
                return;
            }

            MessageBox.Show("Egreso registrado (" + tipo + ": $" + monto.ToString("0.00") + ").");
            txtNombreEgreso.Text = "";
            txtMontoEgreso.Text = "0.00";
        }

        private int SiguienteId(SqlConnection con, SqlTransaction tx, string tabla, string columna)
        {
            SqlCommand cmd = new SqlCommand(
                "Select isnull(max(" + columna + "), 0) + 1 from " + tabla + " with (updlock, holdlock)", con, tx);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}