using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using System.Data.SqlClient;

namespace lab04
{
    public partial class MainWindow : Window
    {

        private string connectionString = @"Server=LAB1502-002\SQLEXPRESS;Database=Neptuno;User Id=chaltontecsup;Password=chaltontecsup;TrustServerCertificate=True;";



        public MainWindow()
        {
            InitializeComponent();
            CargarProductos();
        }

        // Cargar listado de productos usando procedimiento almacenado ListarProductos
        private void CargarProductos()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("ListarProductos", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgProductos.ItemsSource = dt.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        // Evento click para buscar proveedores filtrando por nombre contacto y ciudad
        private void BtnBuscarProveedores_Click(object sender, RoutedEventArgs e)
        {
            string nombreContacto = txtNombreContacto.Text.Trim();
            string ciudad = txtCiudad.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("ListarProveedoresPorNombreYCiudad", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@NombreContacto", nombreContacto);
                        cmd.Parameters.AddWithValue("@Ciudad", ciudad);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgProveedores.ItemsSource = dt.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar proveedores: " + ex.Message);
            }
        }
    }
}