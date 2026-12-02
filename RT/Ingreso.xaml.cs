using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace RT
{
    public partial class Ingreso : UserControl
    {
        List<int> idsProducto = new List<int>();
        List<string> productos = new List<string>();
        List<double> precios = new List<double>();
        double precioActual = 12.00;
        int cantidadActual = 1;

        public Ingreso()
        {
            InitializeComponent();
            // esto es dise;o, para la cosa esta al momento de inicializarse con la fecha
            dpFechaPago.SelectedDate = DateTime.Today;
            lblFechaInsumo.Text = DateTime.Today.ToString("d/MM/yyyy");
            CargarProductos();
        }


        private void CargarProductos()
        {
            idsProducto.Clear();
            productos.Clear();
            precios.Clear();
            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Select id_producto, nombre, precio from Producto order by nombre", con);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            idsProducto.Add(Convert.ToInt32(reader["id_producto"]));
                            productos.Add(reader["nombre"].ToString());
                            precios.Add(Convert.ToDouble(reader["precio"]));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los productos: " + ex.Message);
                return;
            }


            cmbProductoInsumo.Items.Clear();
            foreach (string p in productos) cmbProductoInsumo.Items.Add(p);
            if (productos.Count > 0) cmbProductoInsumo.SelectedIndex = 0;
        }

        // EJEM, no se mueve, dise;o
        // pone el panel en especifico que sea
        private void CmbTipoIngreso_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (panelMembresia == null || panelInsumo == null || panelOtro == null) return;

            panelMembresia.Visibility = Visibility.Collapsed;
            panelInsumo.Visibility = Visibility.Collapsed;
            panelOtro.Visibility = Visibility.Collapsed;

            int opcion = cmbTipoIngreso.SelectedIndex;

            if (opcion == 0)
            {
                panelMembresia.Visibility = Visibility.Visible;
            }
            else if (opcion == 1)
            {
                panelInsumo.Visibility = Visibility.Visible;
            }
            else if (opcion == 2)
            {
                panelOtro.Visibility = Visibility.Visible;
            }
        }

        // Va actualizando el precio en insumo
        private void CmbProductoInsumo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lblProductoTabla == null) return;

            int idx = cmbProductoInsumo.SelectedIndex;
            if (idx >= 0 && idx < productos.Count)
            {
                lblProductoTabla.Text = productos[idx];
                precioActual = precios[idx];
                lblPrecioTabla.Text = "$" + precioActual.ToString("0.00");
                ActualizarTotal();
            }
        }

        // Calculo de CANTIDAD NO TOCAR
        private void BtnSubirCant_Click(object sender, RoutedEventArgs e)
        {
            cantidadActual++;
            txtCantidadInsumo.Text = cantidadActual.ToString();
            ActualizarTotal();
        }
        // Calculo de CANTIDAD NO TOCAR
        private void BtnBajarCant_Click(object sender, RoutedEventArgs e)
        {
            if (cantidadActual > 1)
            {
                cantidadActual--;
                txtCantidadInsumo.Text = cantidadActual.ToString();
                ActualizarTotal();
            }
        }
        // Calculo de CANTIDAD NO TOCAR
        private void TxtCantidadInsumo_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (lblTotalTabla == null) return;

            if (int.TryParse(txtCantidadInsumo.Text, out int num) && num > 0)
            {
                cantidadActual = num;
            }
            else
            {
                cantidadActual = 1;
            }

            ActualizarTotal();
        }
        // Calculo de PRECIO NO TOCAR YA LO HACE SOLITO
        private void ActualizarTotal()
        {
            double total = precioActual * cantidadActual;
            lblTotalTabla.Text = "$" + total.ToString("0.00");
        }

        private void BtnRegistrarIngreso_Click(object sender, RoutedEventArgs e)
        {
            // actualicen aca todo (guardar ingreso y actualizar datos del cliente en BD)
            try
            {
                switch (cmbTipoIngreso.SelectedIndex)
                {
                    case 0:
                        if (!RegistrarMembresia()) return;
                        break;
                    case 1:
                        if (!RegistrarInsumo()) return;
                        break;
                    case 2:
                        if (!RegistrarOtro()) return;
                        break;
                    default:
                        MessageBox.Show("Tipo de ingreso no valido.");
                        return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el ingreso: " + ex.Message);
                return;
            }

            MessageBox.Show("Ingreso registrado con éxito.");
        }

        private bool RegistrarMembresia()
        {
            if (!int.TryParse(txtIdClientePago.Text, out int idCliente))
            {
                MessageBox.Show("Escribe un ID de cliente valido.");
                return false;
            }
            if (!decimal.TryParse(txtMontoMembresia.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Escribe un monto valido.");
                return false;
            }
            if (dpFechaPago.SelectedDate == null)
            {
                MessageBox.Show("Elige la fecha de pago.");
                return false;
            }

            string tipo = ((ComboBoxItem)cmbTipoMembresia.SelectedItem).Content.ToString();
            string metodo = ((ComboBoxItem)cmbMetodoMembresia.SelectedItem).Content.ToString();
            DateTime ini = dpFechaPago.SelectedDate.Value;
            DateTime vence = CalcularVencimiento(tipo, ini);

            using (SqlConnection con = new SqlConnection(inicio.conexion))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        // el cliente debe existir
                        SqlCommand existe = new SqlCommand("Select count(*) from Cliente where id_cliente = @c", con, tx);
                        existe.Parameters.AddWithValue("@c", idCliente);
                        if ((int)existe.ExecuteScalar() == 0)
                        {
                            tx.Rollback();
                            MessageBox.Show("No existe un cliente con ese ID.");
                            return false;
                        }

                        // solo bloquea si tiene una membresía aún vigente (el estado no se actualiza solo al vencer)
                        SqlCommand tieneMembresia = new SqlCommand(
                        "Select count(*) from Membresia where id_cliente = @c and fechaVencimiento >= @ini",
                        con, tx);
                        tieneMembresia.Parameters.AddWithValue("@c", idCliente);
                        tieneMembresia.Parameters.AddWithValue("@ini", ini);
                        if ((int)tieneMembresia.ExecuteScalar() > 0)
                        {
                            tx.Rollback();
                            MessageBox.Show("El cliente ya tiene una membresía vigente.");
                            return false;
                        }

                        int idMembresia = SiguienteId(con, tx, "Membresia", "id_membresia");
                        SqlCommand mem = new SqlCommand(
                            "Insert into Membresia (id_membresia, fechaInicio, fechaVencimiento, tipo, estado, monto, id_cliente) " +
                            "values (@id, @ini, @ven, @tipo, 'Activa', @monto, @cli)", con, tx);
                        mem.Parameters.AddWithValue("@id", idMembresia);
                        mem.Parameters.AddWithValue("@ini", ini);
                        mem.Parameters.AddWithValue("@ven", vence);
                        mem.Parameters.AddWithValue("@tipo", tipo);
                        mem.Parameters.AddWithValue("@monto", monto);
                        mem.Parameters.AddWithValue("@cli", idCliente);
                        mem.ExecuteNonQuery();

                        int idPago = SiguienteId(con, tx, "Pago", "id_pago");
                        SqlCommand pago = new SqlCommand(
                            "Insert into Pago (id_pago, monto, tipoCuota, fecha, [plan], id_cliente) " +
                            "values (@id, @monto, @cuota, @fecha, @plan, @cli)", con, tx);
                        pago.Parameters.AddWithValue("@id", idPago);
                        pago.Parameters.AddWithValue("@monto", monto);
                        pago.Parameters.AddWithValue("@cuota", metodo);   // Efectivo / Transferencia
                        pago.Parameters.AddWithValue("@fecha", ini);
                        pago.Parameters.AddWithValue("@plan", tipo);
                        pago.Parameters.AddWithValue("@cli", idCliente);
                        pago.ExecuteNonQuery();


                        InsertarIngreso(con, tx, ini, monto, "Membresía " + tipo, idMembresia, idPago, null);

                        SqlCommand cli = new SqlCommand(
                            "Update Cliente set estadoMembresia = 'Activa', ultimoAcceso = GETDATE() where id_cliente = @cli", con, tx);
                        cli.Parameters.AddWithValue("@cli", idCliente);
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
            return true;
        }

        private bool RegistrarInsumo()
        {
            int idx = cmbProductoInsumo.SelectedIndex;
            if (idx < 0 || idx >= idsProducto.Count)
            {
                MessageBox.Show("Selecciona un producto.");
                return false;
            }

            int idProducto = idsProducto[idx];
            decimal subtotal = (decimal)precioActual * cantidadActual;

            using (SqlConnection con = new SqlConnection(inicio.conexion))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        // descuenta stock solo si alcanza
                        SqlCommand stock = new SqlCommand(
                            "Update Producto set stock = stock - @cant where id_producto = @prod and stock >= @cant", con, tx);
                        stock.Parameters.AddWithValue("@cant", cantidadActual);
                        stock.Parameters.AddWithValue("@prod", idProducto);
                        if (stock.ExecuteNonQuery() == 0)
                        {
                            tx.Rollback();
                            MessageBox.Show("No hay suficiente stock de " + productos[idx] + ".");
                            return false;
                        }

                        int idVenta = SiguienteId(con, tx, "Venta", "id_venta");
                        SqlCommand venta = new SqlCommand(
                            "Insert into Venta (id_venta, fecha, total, id_cliente) values (@id, GETDATE(), @total, NULL)", con, tx);
                        venta.Parameters.AddWithValue("@id", idVenta);
                        venta.Parameters.AddWithValue("@total", subtotal);
                        venta.ExecuteNonQuery();

                        SqlCommand det = new SqlCommand(
                            "Insert into VentaDetalle (cantidad, subtotal, id_venta, id_producto) values (@cant, @sub, @venta, @prod)", con, tx);
                        det.Parameters.AddWithValue("@cant", cantidadActual);
                        det.Parameters.AddWithValue("@sub", subtotal);
                        det.Parameters.AddWithValue("@venta", idVenta);
                        det.Parameters.AddWithValue("@prod", idProducto);
                        det.ExecuteNonQuery();

                        // La tabla Ingresos enlaza la venta
                        InsertarIngreso(con, tx, DateTime.Now, subtotal, productos[idx] + " x" + cantidadActual, null, null, idVenta);

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            txtCantidadInsumo.Text = "1";
            return true;
        }

        // se guarda en Ingresos con nombre "Otros
        private bool RegistrarOtro()
        {
            if (!decimal.TryParse(txtMontoOtro.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Escribe un monto valido.");
                return false;
            }

            using (SqlConnection con = new SqlConnection(inicio.conexion))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        InsertarIngreso(con, tx, DateTime.Now, monto, "Otros", null, null, null);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            txtMontoOtro.Text = "0.00";
            txtDescripcionOtro.Text = "";
            return true;
        }

        // Inserta en Ingresos

        private void InsertarIngreso(SqlConnection con, SqlTransaction tx, DateTime fecha, decimal monto,
                             string nombre, int? idMembresia, int? idPago, int? idVenta)
        {
            int idIngreso = SiguienteId(con, tx, "Ingresos", "id_ingreso");
            SqlCommand cmd = new SqlCommand(
                "Insert into Ingresos (id_ingreso, nombre, fecha, monto, id_membresia, id_pago, id_venta) " +
                "values (@id, @nombre, @fecha, @monto, @mem, @pago, @venta)", con, tx);
            cmd.Parameters.AddWithValue("@id", idIngreso);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@fecha", fecha);
            cmd.Parameters.AddWithValue("@monto", monto);
            cmd.Parameters.AddWithValue("@mem", (object?)idMembresia ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@pago", (object?)idPago ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@venta", (object?)idVenta ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        private int SiguienteId(SqlConnection con, SqlTransaction tx, string tabla, string columna)
        {
            SqlCommand cmd = new SqlCommand(
                "Select isnull(max(" + columna + "), 0) + 1 from " + tabla + " with (updlock, holdlock)", con, tx);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private DateTime CalcularVencimiento(string tipo, DateTime inic)
        {
            if (tipo == "Día") return inic.AddDays(1);
            if (tipo == "Semana") return inic.AddDays(7);
            return inic.AddMonths(1);
        }
    }
}
