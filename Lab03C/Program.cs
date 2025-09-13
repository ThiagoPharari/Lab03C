using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;

namespace Lab03C
{
    class Program
    {
        
        static string connectionString = @"Server=LAB411-024\SQLEXPRESS;Database=Tecsup2023DB;Trusted_Connection=True;";

        static void Main(string[] args)
        {
            Console.WriteLine("=== Console App - Tecsup2023DB ===");

            // 1. Obtener estudiantes como DataTable
            DataTable studentsTable = GetStudentsDataTable();
            Console.WriteLine("\n--- Estudiantes desde DataTable ---");
            foreach (DataRow row in studentsTable.Rows)
            {
                Console.WriteLine($"ID: {row["StudentId"]}, Nombre: {row["Name"]}, Nota: {row["Grade"]}");
            }

            // 2. Obtener estudiantes como Lista de Objetos
            List<Student> studentsList = GetStudentsList();
            Console.WriteLine("\n--- Estudiantes desde List<Student> ---");
            foreach (var student in studentsList)
            {
                Console.WriteLine($"ID: {student.StudentId}, Nombre: {student.Name}, Nota: {student.Grade}");
            }

            Console.WriteLine("\nPresiona una tecla para salir...");
            Console.ReadKey();
        }

        // Función 1: Retorna los estudiantes en un DataTable
        static DataTable GetStudentsDataTable()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT StudentId, Name, Grade FROM Students";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }

            return dt;
        }

        static List<Student> GetStudentsList()
        {
            List<Student> students = new List<Student>
    {
        new Student { StudentId = 1, Name = "Andrea Rojas", Grade = 18.50m },
        new Student { StudentId = 2, Name = "Javier Mendoza", Grade = 15.20m },
        new Student { StudentId = 3, Name = "Camila Ortega", Grade = 19.00m },
        new Student { StudentId = 4, Name = "Fernando Silva", Grade = 14.70m },
        new Student { StudentId = 5, Name = "Valeria Soto", Grade = 16.80m },
        new Student { StudentId = 6, Name = "Miguel Castro", Grade = 12.90m },
        new Student { StudentId = 7, Name = "Gabriela Ruiz", Grade = 20.00m },
        new Student { StudentId = 8, Name = "Ricardo Peña", Grade = 13.40m },
        new Student { StudentId = 9, Name = "Patricia Herrera", Grade = 17.60m },
        new Student { StudentId = 10, Name = "Oscar López", Grade = 11.80m }
    };

            return students;
        }
    }

    // Clase Student
    class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public decimal Grade { get; set; }
    }
}