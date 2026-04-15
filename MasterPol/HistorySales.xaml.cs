using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Data.SqlClient;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MasterPol
{
    /// <summary>
    /// Логика взаимодействия для HistorySales.xaml
    /// </summary>
    public partial class HistorySales : Window
    {
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=MasterPolDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private DataTable historysales;
        public HistorySales()
        {
            InitializeComponent();
            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT partner_sales_history.id, partner.name AS partner_name, product.name AS product_name, partner_sales_history.sale_date, partner_sales_history.quantity, partner_sales_history.total_amount"+
                        " FROM partner_sales_history"+
                        " JOIN partner ON partner.id = partner_sales_history.partner_id"+
                        " JOIN product ON product.id = partner_sales_history.product_id;";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    historysales = new DataTable();
                    adapter.Fill(historysales);
                    HistorySalesGrid.ItemsSource = historysales.DefaultView;
                }
            }
            catch (Exception ex)
            { 
                MessageBox.Show($"Не удалось загрузить данные из базы.\n{ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
