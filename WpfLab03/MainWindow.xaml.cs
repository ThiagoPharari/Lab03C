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


namespace WpfLab03
{
    public partial class MainWindow : Window
    {
        static string connectionString = @"Server=LAB411-024\SQLEXPRESS;Database=Tecsup2023DB;Trusted_Connection=True;";

        public MainWindow()
        {
            InitializeComponent();
            CargarEstudiantes(); // Mostrar todos al inicio
        }

        // Clase modelo
        public class Student
        {
            public int StudentId { get; set; }
            public string Name { get; set; }
            public decimal Grade { get; set; }
        }

        // Cargar todos los estudiantes o según un filtro de nombre
        private void CargarEstudiantes(string filtro = "")
        {
            List<Student> students = new List<Student>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT StudentId, Name, Grade FROM Students";
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    query += " WHERE Name LIKE @filtro";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                    }

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                StudentId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Grade = reader.GetDecimal(2)
                            });
                        }
                    }
                }
            }

            dgStudents.ItemsSource = students;
        }

        // Botón buscar
        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            CargarEstudiantes(filtro);
        }
    }
}