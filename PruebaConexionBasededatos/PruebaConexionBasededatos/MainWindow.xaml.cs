using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PruebaConexionBasededatos
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string ruta = "zoologico.db"; // Se creará en la carpeta .exe
            string connectionString = $"Data Source={ruta};Version=3;";

            try
            {
                using (var con = new SQLiteConnection(connectionString))
                {
                    con.Open();   // ← AQUÍ SE CREA EL ARCHIVO SI NO EXISTE

                    string sql = "CREATE TABLE IF NOT EXISTS zoologico (Id INTEGER PRIMARY KEY, Nombre TEXT, Ciudad TEXT)";
                    using (var cmd = new SQLiteCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string sql2 = "CREATE TABLE IF NOT EXISTS animal (Id INTEGER PRIMARY KEY, Nombre TEXT)";
                    using (var cmd = new SQLiteCommand(sql2, con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string sql3 = "CREATE TABLE IF NOT EXISTS animal_zoologico (animalId INTEGER, zoologicoId INTEGER, PRIMARY KEY (animalId, zoologicoId),    FOREIGN KEY(animalId) REFERENCES animal(Id),   FOREIGN KEY(zoologicoId) REFERENCES zoologico(Id))";
                    using (var cmd = new SQLiteCommand(sql3, con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string sqlInsertZoologico = @"
        INSERT INTO zoologico (Nombre, Ciudad) VALUES
        ('Zoo Madrid', 'Madrid'),
        ('Zoo Barcelona', 'Barcelona'),
        ('Zoo Sevilla', 'Sevilla')";
                    using (var cmd = new SQLiteCommand(sqlInsertZoologico, con))
                        cmd.ExecuteNonQuery();


                    string sqlInsertAnimal = @"
        INSERT INTO animal (Nombre) VALUES
        ('Leon'),
        ('Gato'),
        ('Hipopotamo'),
        ('Tigre')";
                    using (var cmd = new SQLiteCommand(sqlInsertAnimal, con))
                        cmd.ExecuteNonQuery();


                    string sqlInsertAnimalZoologico = @"
        INSERT INTO animal_zoologico (animalId, zoologicoId) VALUES
        (1, 1),
        (1, 2),
        (2, 1),
        (3, 4),
        (4, 3)";
                    using (var cmd = new SQLiteCommand(sqlInsertAnimalZoologico, con))
                        cmd.ExecuteNonQuery();

                }

                

            

                MessageBox.Show("Base de datos creada correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void ButtonMostrarDatos_Click(object sender, RoutedEventArgs e)
        {
            string ruta = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mi_base.db");
            string connectionString = $"Data Source={ruta};Version=3;";

            using (var con = new SQLiteConnection(connectionString))
            {
                con.Open();

                // Leer animales
                string sqlAnimales = "SELECT * FROM animal";
                using (var cmd = new SQLiteCommand(sqlAnimales, con))
                using (var adapter = new SQLiteDataAdapter(cmd))
                {
                    System.Data.DataTable dt = new System.Data.DataTable();
                    adapter.Fill(dt);
                    dataGridDatos.ItemsSource = dt.DefaultView;
                }

                // Para mostrar zoológicos en otro DataGrid, necesitarías otro DataGrid
                // o cambiar la consulta a una unión de tablas si quieres ver relaciones
            }
        }
    }
}
