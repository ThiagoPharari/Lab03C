using System.Text;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;


namespace WpfLab03
{
    public partial class MainWindow : Window
    {
        string connectionString = @"Server=LAB411-024\SQLEXPRESS;Database=Neptuno;Trusted_Connection=True;";

        public MainWindow()
        {
            InitializeComponent();
            CargarProductos();
            CargarCategorias();
        }

        private async void CargarProductos()
        {
            try
            {
                List<Producto> productos = new List<Producto>();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("USP_ListarProductos", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                        {
                            while (await dr.ReadAsync())
                            {
                                Producto producto = new Producto
                                {
                                    IdProducto = dr.GetInt32(dr.GetOrdinal("idproducto")),
                                    NombreProducto = dr.GetString(dr.GetOrdinal("nombreProducto")),
                                    IdProveedor = dr.IsDBNull(dr.GetOrdinal("idProveedor")) ? 0 : dr.GetInt32(dr.GetOrdinal("idProveedor")),
                                    IdCategoria = dr.IsDBNull(dr.GetOrdinal("idCategoria")) ? 0 : dr.GetInt32(dr.GetOrdinal("idCategoria")),
                                    CantidadPorUnidad = dr.IsDBNull(dr.GetOrdinal("cantidadPorUnidad")) ? string.Empty : dr.GetString(dr.GetOrdinal("cantidadPorUnidad")),
                                    precioUnidad = dr.IsDBNull(dr.GetOrdinal("precioUnidad")) ? 0 : dr.GetDecimal(dr.GetOrdinal("precioUnidad"))
                                };

                                productos.Add(producto);
                            }
                        }
                    }
                }

                dgProductos.ItemsSource = productos;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}");
            }
        }

        private async void CargarCategorias()
        {
            try
            {
                List<Categoria> categorias = new List<Categoria>();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("USP_ListarCategorias", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                        {
                            while (await dr.ReadAsync())
                            {
                                Categoria categoria = new Categoria
                                {
                                    IdCategoria = dr.GetInt32(dr.GetOrdinal("idCategoria")),
                                    NombreCategoria = dr.GetString(dr.GetOrdinal("nombreCategoria")),
                                    Descripcion = dr.IsDBNull(dr.GetOrdinal("descripcion")) ? string.Empty : dr.GetString(dr.GetOrdinal("descripcion"))
                                };

                                categorias.Add(categoria);
                            }
                        }
                    }
                }

                dgCategorias.ItemsSource = categorias;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar categorías: {ex.Message}");
            }
        }
    }

    // Clases modelo (deben estar definidas en tu proyecto)
    public class Producto
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public int IdProveedor { get; set; }
        public int IdCategoria { get; set; }
        public string CantidadPorUnidad { get; set; }
        public decimal precioUnidad { get; set; }
    }

    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; }
        public string Descripcion { get; set; }
    }
}