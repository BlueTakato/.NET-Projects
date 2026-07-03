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

namespace AppBusinessWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=WPFProject;Trusted_Connection=True;TrustServerCertificate=True;";

        private int idSelected = 0;

        private void WindowLoaded(object sender, RoutedEventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error connecting to database: \n {ex}");
                    throw;
                }
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            //Validate input fields
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }


            //Add product to database (placeholder code)
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    //Parameted query
                    string query = "";
                    if (idSelected == 0)//id 0 means we are adding a new product, otherwise we are updating an existing product
                    {
                        query = "INSERT INTO Products (ProductName, Price, Stock) " +
                                "VALUES (@ProductName, @Price, @Stock)";

                    }
                    else
                    {
                        query = "UPDATE Products SET ProductName = @ProductName, Price = @Price, Stock = @Stock " +
                                "WHERE Id = @Id";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductName", txtName.Text);
                    cmd.Parameters.AddWithValue("@Price", txtPrice.Text);
                    cmd.Parameters.AddWithValue("@Stock", txtStock.Text);
                    if (idSelected != 0)
                    {
                        cmd.Parameters.AddWithValue("@Id", idSelected);
                    }
                    //After saving id, we reset it to 0 to avoid updating the same product again
                    idSelected = 0;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Product added/updated successfully!");
                    ClearForm();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: \n {ex}");
                throw;
            }
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtName.Focus();
        }

        private void BtnRead_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem == null)
            {
                MessageBox.Show("Please select a product to edit.");
                return;
            }
            DataRowView selectedRow = (DataRowView)((Button)e.Source).DataContext;
            idSelected = Convert.ToInt32(selectedRow["Id"]);
            txtName.Text = selectedRow["ProductName"].ToString();

            txtPrice.Text = selectedRow["Price"].ToString();
            txtPrice.Text = txtPrice.Text.Replace(',', '.');

            txtStock.Text = selectedRow["Stock"].ToString();

            MainTab.SelectedIndex = 0; //Switch to the first tab (Add/Edit) to edit the selected product
        }
        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem == null)
            {
                MessageBox.Show("Please select a product to edit.");
                return;
            }

            DataRowView selectedRow = (DataRowView)((Button)e.Source).DataContext;
            int id = (int)selectedRow["Id"];

            var result = MessageBox.Show($"Are you sure you want to remove the product with Id {id}?", "Confirm Remove", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "DELETE FROM Products WHERE Id = @Id";
                        SqlCommand cmd = new SqlCommand(query, conn);

                        cmd.Parameters.AddWithValue("@id", id);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading data: \n {ex}");
                    throw;
                }
            }
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, ProductName, Price, Stock FROM Products";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    System.Diagnostics.Debug.WriteLine("Data loaded successfully: " + dt.Rows.Count + " rows.");

                    dgProducts.ItemsSource = null;
                    dgProducts.ItemsSource = dt.DefaultView;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: \n {ex}");
                throw;
            }
        }
    }
}