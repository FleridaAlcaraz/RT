using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace RT
{
    public partial class GestionEjercicios : UserControl
    {
       
        static readonly string CARPETA_VIDEOS = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"\\LUCARIO\vid");

        // Datos cargados de la tabla Ejercicio (mismo índice que el combo)
        List<int> ids = new List<int>();
        List<string> categorias = new List<string>();
        List<string> nombres = new List<string>();
        List<string> videos = new List<string>();        // nombre del archivo (columna urlVideo)
        List<string> descripciones = new List<string>();

        string videoNuevo = "";       // ruta completa del video elegido
        string videoReemplazo = "";   // ruta completa del video de reemplazo

        public GestionEjercicios()
        {
            InitializeComponent();
            CargarEjercicios();
            LlenarCombo();
        }

        // Carga los ejercicios desde la BD
        private void CargarEjercicios()
        {
            ids.Clear();
            categorias.Clear();
            nombres.Clear();
            videos.Clear();
            descripciones.Clear();
            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "Select id_ejercicio, nombre, descripcion, urlVideo, grupoMuscular from Ejercicio order by nombre", con);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ids.Add(Convert.ToInt32(r["id_ejercicio"]));
                            nombres.Add(r["nombre"].ToString());
                            descripciones.Add(r["descripcion"].ToString());
                            videos.Add(r["urlVideo"].ToString());
                            categorias.Add(r["grupoMuscular"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los ejercicios: " + ex.Message);
            }
        }

        private void LlenarCombo()
        {
            cmbEjercicioEditar.Items.Clear();

            for (int i = 0; i < nombres.Count; i++)
            {
                cmbEjercicioEditar.Items.Add(nombres[i] + " (" + categorias[i] + ")");
            }
        }

       
        private string ElegirVideo()
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Videos (*.mp4;*.avi;*.mov)|*.mp4;*.avi;*.mov";

            if (dialogo.ShowDialog() == true)
            {
                return dialogo.FileName;
            }

            return "";
        }
        // no le muevan, es para el video
        private void BtnSubirVideoNuevo_Click(object sender, RoutedEventArgs e)
        {
            string elegido = ElegirVideo();
            if (elegido != "")
            {
                videoNuevo = elegido;
                lblVideoNuevo.Text = Path.GetFileName(videoNuevo);
            }
        }

        // Copia el video a la carpeta de videos y regresa el nombre con el que quedó
        private string GuardarVideo(string origen, int idEjercicio)
        {
            Directory.CreateDirectory(CARPETA_VIDEOS);
            string nombre = "ejercicio_" + idEjercicio + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(origen);
            File.Copy(origen, Path.Combine(CARPETA_VIDEOS, nombre));
            return nombre;
        }

        // Borra un video de la carpeta (si no se puede, se ignora)
        private void BorrarVideo(string nombre)
        {
            try
            {
                if (nombre != "") File.Delete(Path.Combine(CARPETA_VIDEOS, nombre));
            }
            catch { }
        }

        private int SiguienteId(SqlConnection con, SqlTransaction tx, string tabla, string columna)
        {
            SqlCommand cmd = new SqlCommand(
                "Select isnull(max(" + columna + "), 0) + 1 from " + tabla + " with (updlock, holdlock)", con, tx);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void BtnAgregarEjercicio_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombreNuevo.Text.Trim();
            if (nombre == "")
            {
                MessageBox.Show("Escribe el nombre del ejercicio.");
                return;
            }

            ComboBoxItem catItem = (ComboBoxItem)cmbCategoriaNuevo.SelectedItem;
            string categoria = catItem.Content.ToString();
            string guardado = "";

            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            int id = SiguienteId(con, tx, "Ejercicio", "id_ejercicio");
                            if (videoNuevo != "") guardado = GuardarVideo(videoNuevo, id);

                            SqlCommand cmd = new SqlCommand(
                                "Insert into Ejercicio (id_ejercicio, nombre, descripcion, urlVideo, grupoMuscular) " +
                                "values (@id, @nombre, @desc, @video, @grupo)", con, tx);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@nombre", nombre);
                            cmd.Parameters.AddWithValue("@desc", txtDescripcionNuevo.Text.Trim());
                            cmd.Parameters.AddWithValue("@video", guardado);
                            cmd.Parameters.AddWithValue("@grupo", categoria);
                            cmd.ExecuteNonQuery();

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            BorrarVideo(guardado);
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar el ejercicio: " + ex.Message);
                return;
            }

            txtNombreNuevo.Text = "";
            txtDescripcionNuevo.Text = "";
            videoNuevo = "";
            lblVideoNuevo.Text = "Ningún archivo seleccionado";

            CargarEjercicios();
            LlenarCombo();
            MessageBox.Show("Ejercicio agregado.");
        }

        // NO LE MUEVAN, CARGA DATOS ESTA MAE
        private void CmbEjercicioEditar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int idx = cmbEjercicioEditar.SelectedIndex;
            if (idx < 0)
            {
                panelCamposEditar.Visibility = Visibility.Collapsed;
                return;
            }

            panelCamposEditar.Visibility = Visibility.Visible;
            txtNombreEditar.Text = nombres[idx];
            txtDescripcionEditar.Text = descripciones[idx];
            runVideoActual.Text = videos[idx] == "" ? "ninguno" : videos[idx];

            videoReemplazo = "";
            lblVideoReemplazo.Text = "Sin cambio de video";

            for (int i = 0; i < cmbCategoriaEditar.Items.Count; i++)
            {
                ComboBoxItem item = (ComboBoxItem)cmbCategoriaEditar.Items[i];
                if (item.Content.ToString() == categorias[idx])
                {
                    cmbCategoriaEditar.SelectedIndex = i;
                    break;
                }
            }
        }

        private void BtnReemplazarVideo_Click(object sender, RoutedEventArgs e)
        {
            string elegido = ElegirVideo();
            if (elegido != "")
            {
                videoReemplazo = elegido;
                lblVideoReemplazo.Text = "Nuevo: " + Path.GetFileName(videoReemplazo);
            }
        }

        private void BtnGuardarCambios_Click(object sender, RoutedEventArgs e)
        {
            int idx = cmbEjercicioEditar.SelectedIndex;
            if (idx < 0) return;

            string nombre = txtNombreEditar.Text.Trim();
            if (nombre == "")
            {
                MessageBox.Show("Escribe el nombre del ejercicio.");
                return;
            }

            int id = ids[idx];
            string categoria = ((ComboBoxItem)cmbCategoriaEditar.SelectedItem).Content.ToString();
            string videoAnterior = videos[idx];
            string videoFinal = videoAnterior;
            string guardado = "";

            try
            {
                using (SqlConnection con = new SqlConnection(inicio.conexion))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            // si hay video de reemplazo, se copia y se usa su nombre nuevo
                            if (videoReemplazo != "")
                            {
                                guardado = GuardarVideo(videoReemplazo, id);
                                videoFinal = guardado;
                            }

                            SqlCommand cmd = new SqlCommand(
                                "Update Ejercicio set nombre = @nombre, descripcion = @desc, urlVideo = @video, " +
                                "grupoMuscular = @grupo where id_ejercicio = @id", con, tx);
                            cmd.Parameters.AddWithValue("@nombre", nombre);
                            cmd.Parameters.AddWithValue("@desc", txtDescripcionEditar.Text.Trim());
                            cmd.Parameters.AddWithValue("@video", videoFinal);
                            cmd.Parameters.AddWithValue("@grupo", categoria);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            BorrarVideo(guardado);
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los cambios: " + ex.Message);
                return;
            }

            // ya guardado en BD, se borra el video viejo
            if (guardado != "") BorrarVideo(videoAnterior);

            CargarEjercicios();
            LlenarCombo();
            cmbEjercicioEditar.SelectedIndex = ids.IndexOf(id);
            lblVideoReemplazo.Text = guardado != "" ? "Video reemplazado." : "Sin cambio de video";
            MessageBox.Show("Cambios guardados.");
        }
    }
}