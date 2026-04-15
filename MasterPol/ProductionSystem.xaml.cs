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
    /// Логика взаимодействия для ProductionSystem.xaml
    /// </summary>
    public partial class ProductionSystem : Window
    {
        public ProductionSystem()
        {
            InitializeComponent();
            LoadProduction();
        }

        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=MasterPolDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private DataTable production;
        private int selectedPartnerId = -1;
        
        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {

            this.Close();
        }

        private void LoadProduction()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM product";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    production = new DataTable();
                    adapter.Fill(production);

                    ProductGrid.ItemsSource = production.DefaultView;
                    TotalCountText.Text = production.Rows.Count.ToString();
                    UpdateStatus("Данные загружены успешно", true);
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Ошибка загрузки данных: {ex.Message}", false);
                MessageBox.Show($"Не удалось загрузить данные из базы.\n{ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatus(string message, bool isSuccess)
        {
            StatusText.Text = isSuccess ? $"✓ {message}" : $"✗ {message}";
            StatusText.Foreground = isSuccess ?
                (System.Windows.Media.Brush)System.Windows.Application.Current.Resources["#67BA80"] :
                System.Windows.Media.Brushes.Red;
        }

        private void PartnersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductGrid.SelectedItem != null)
            {
                DataRowView selectedRow = (DataRowView)ProductGrid.SelectedItem;
                selectedPartnerId = Convert.ToInt32(selectedRow["Id"]);
                FillForm(selectedRow);
                UpdateStatus($"Выбран партнер: {selectedRow["sku"]}", true);
            }
        }


        private void FillForm(DataRowView row)
        {
            ProductID.Text = row["Id"].ToString();
            ArticulBox.Text = row["sku"].ToString();
            TypeBox.Text = row["type"].ToString();
            DescriptionBox.Text = row["description"].ToString();
            MinPriceBox.Text = row["min_partner_price"].ToString();
            LengthBox.Text = row["pack_length_cm"].ToString();
            WidthBox.Text = row["pack_width_cm"].ToString();
            HeightBox.Text = row["pack_height_cm"].ToString();
            WeightNetBox.Text = row["weight_net_kg"].ToString();
            WeightGrossBox.Text = row["weight_gross_kg"].ToString();
            TimeProductionBox.Text = row["production_time_hours"].ToString();
            CostPriceBox.Text = row["cost_price"].ToString();
            WorkshopBox.Text = row["workshop"].ToString();
            RequiredWorkersBox.Text = row["required_workers"].ToString();
        }
        private void ClearForm()
        {
            ProductID.Text = "";
            ArticulBox.Text = "";
            TypeBox.Text = "";
            DescriptionBox.Text = "";
            MinPriceBox.Text = "";
            LengthBox.Text = "";
            WidthBox.Text = "";
            HeightBox.Text = "";
            WeightNetBox.Text = "";
            WeightGrossBox.Text = "";
            TimeProductionBox.Text = "";
            CostPriceBox.Text = "";
            WorkshopBox.Text = "";
            RequiredWorkersBox.Text = "";

            selectedPartnerId = -1;
            ProductGrid.SelectedItem = null;
            UpdateStatus("Форма очищена", true);
        }

        private void AddProduction_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO product (sku, type, description, min_partner_price, pack_length_cm, pack_width_cm, pack_height_cm, weight_net_kg, weight_gross_kg, production_time_hours, cost_price,workshop,required_workers) 
                                   VALUES (@sku, @type, @description, @min_partner_price, @pack_length_cm, @pack_width_cm, @pack_height_cm, @weight_net_kg, @weight_gross_kg, @production_time_hours, @cost_price,@workshop, @required_workers)";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@sku", ArticulBox.Text.Trim());
                    command.Parameters.AddWithValue("@type", string.IsNullOrEmpty(TypeBox.Text) ? (object)DBNull.Value : TypeBox.Text.Trim());
                    command.Parameters.AddWithValue("@description", string.IsNullOrEmpty(DescriptionBox.Text) ? (object)DBNull.Value : DescriptionBox.Text.Trim());
                    command.Parameters.AddWithValue("@min_partner_price", string.IsNullOrEmpty(MinPriceBox.Text) ? (object)DBNull.Value : MinPriceBox.Text.Trim());
                    command.Parameters.AddWithValue("@pack_length_cm", string.IsNullOrEmpty(LengthBox.Text) ? (object)DBNull.Value : LengthBox.Text.Trim());
                    command.Parameters.AddWithValue("@pack_width_cm", string.IsNullOrEmpty(WidthBox.Text) ? (object)DBNull.Value : WidthBox.Text.Trim());
                    command.Parameters.AddWithValue("@pack_height_cm", string.IsNullOrEmpty(HeightBox.Text) ? (object)DBNull.Value : HeightBox.Text.Trim());
                    command.Parameters.AddWithValue("@weight_net_kg", string.IsNullOrEmpty(WeightNetBox.Text) ? (object)DBNull.Value : int.Parse(WeightNetBox.Text));
                    command.Parameters.AddWithValue("@weight_gross_kg", string.IsNullOrEmpty(WeightGrossBox.Text) ? (object)DBNull.Value : int.Parse(WeightGrossBox.Text));
                    command.Parameters.AddWithValue("@production_time_hours", string.IsNullOrEmpty(TimeProductionBox.Text) ? (object)DBNull.Value : int.Parse(TimeProductionBox.Text));
                    command.Parameters.AddWithValue("@cost_price", string.IsNullOrEmpty(CostPriceBox.Text) ? (object)DBNull.Value : int.Parse(CostPriceBox.Text));
                    command.Parameters.AddWithValue("@workshop", string.IsNullOrEmpty(WorkshopBox.Text) ? (object)DBNull.Value : int.Parse(WorkshopBox.Text));
                    command.Parameters.AddWithValue("@required_workers)", string.IsNullOrEmpty(RequiredWorkersBox.Text) ? (object)DBNull.Value : int.Parse(RequiredWorkersBox.Text));


                    command.ExecuteNonQuery();

                    LoadProduction();
                    ClearForm();
                    UpdateStatus("Продукт успешно добавлен", true);
                    MessageBox.Show("Новый продукт добавлен в систему!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Ошибка при добавлении: {ex.Message}", false);
                MessageBox.Show($"Не удалось добавить продукта.\n{ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateProduction_Click(object sender, RoutedEventArgs e)
        {
            if (selectedPartnerId == -1 && string.IsNullOrEmpty(ProductID.Text))
            {
                MessageBox.Show("Выберите продукта для редактирования",
                              "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                int id = selectedPartnerId != -1 ? selectedPartnerId : int.Parse(ProductID.Text);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Product SET 
                                   sku = @sku,
                                   type = @type,
                                   description = @description,
                                   min_partner_price = @min_partner_price,
                                   pack_length_cm = @pack_length_cm,
                                   pack_width_cm = @pack_width_cm,
                                   pack_height_cm = @pack_height_cm,
                                   weight_net_kg = @weight_net_kg,
                                   weight_gross_kg = @weight_gross_kg,
                                   production_time_hours = @production_time_hours,
                                   cost_price = @cost_price,
                                   workshop = @workshop,
                                   required_workers = @required_workers
                                   WHERE ID = @id";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@sku", ArticulBox.Text.Trim());
                    command.Parameters.AddWithValue("@type", string.IsNullOrEmpty(TypeBox.Text) ? (object)DBNull.Value : TypeBox.Text.Trim());
                    command.Parameters.AddWithValue("@description", string.IsNullOrEmpty(DescriptionBox.Text) ? (object)DBNull.Value : DescriptionBox.Text.Trim());
                    command.Parameters.AddWithValue("@min_partner_price", string.IsNullOrEmpty(MinPriceBox.Text) ? (object)DBNull.Value : MinPriceBox.Text.Trim());
                    command.Parameters.AddWithValue("@pack_length_cm", string.IsNullOrEmpty(LengthBox.Text) ? (object)DBNull.Value : LengthBox.Text.Trim());
                    command.Parameters.AddWithValue("@pack_width_cm", string.IsNullOrEmpty(WidthBox.Text) ? (object)DBNull.Value : WidthBox.Text.Trim());
                    command.Parameters.AddWithValue("@pack_height_cm", string.IsNullOrEmpty(HeightBox.Text) ? (object)DBNull.Value : HeightBox.Text.Trim());
                    command.Parameters.AddWithValue("@weight_net_kg", string.IsNullOrEmpty(WeightNetBox.Text) ? (object)DBNull.Value : int.Parse(WeightNetBox.Text));
                    command.Parameters.AddWithValue("@weight_gross_kg", string.IsNullOrEmpty(WeightGrossBox.Text) ? (object)DBNull.Value : int.Parse(WeightGrossBox.Text));
                    command.Parameters.AddWithValue("@production_time_hours", string.IsNullOrEmpty(TimeProductionBox.Text) ? (object)DBNull.Value : int.Parse(TimeProductionBox.Text));
                    command.Parameters.AddWithValue("@cost_price", string.IsNullOrEmpty(CostPriceBox.Text) ? (object)DBNull.Value : int.Parse(CostPriceBox.Text));
                    command.Parameters.AddWithValue("@workshop", string.IsNullOrEmpty(WorkshopBox.Text) ? (object)DBNull.Value : int.Parse(WorkshopBox.Text));
                    command.Parameters.AddWithValue("@required_workers", string.IsNullOrEmpty(RequiredWorkersBox.Text) ? (object)DBNull.Value : int.Parse(RequiredWorkersBox.Text));


                    command.ExecuteNonQuery();

                    LoadProduction();
                    ClearForm();
                    UpdateStatus("Данные продукта обновлены", true);
                    MessageBox.Show("Данные продукта успешно обновлены!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Ошибка при обновлении: {ex.Message}", false);
                MessageBox.Show($"Не удалось обновить данные.\n{ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeletePartner_Click(object sender, RoutedEventArgs e)
        {
            if (selectedPartnerId == -1)
            {
                MessageBox.Show("Выберите продукт для удаления",
                              "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string partnerName = "";
            if (ProductGrid.SelectedItem != null)
            {
                DataRowView row = (DataRowView)ProductGrid.SelectedItem;
                partnerName = row["partner_name"].ToString();
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить продукт '{partnerName}'?\nЭто действие невозможно отменить.",
                                        "Подтверждение удаления",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "DELETE FROM Product WHERE ID = @ID";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@ID", selectedPartnerId);
                        command.ExecuteNonQuery();

                        LoadProduction();
                        ClearForm();
                        UpdateStatus("Партнер удален из системы", true);
                        MessageBox.Show("Партнер успешно удален!", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    UpdateStatus($"Ошибка при удалении: {ex.Message}", false);
                    MessageBox.Show($"Не удалось удалить партнера.\n{ex.Message}",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        
            private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(ArticulBox.Text))
            {
                MessageBox.Show("Введите артикул продукта", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                ArticulBox.Focus();
                return false;
            }

            if (ArticulBox.Text.Length < 3)
            {
                MessageBox.Show("Артикул должен содержать минимум 3 символа", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                ArticulBox.Focus();
                return false;
            }

            if (ArticulBox.Text.Length > 50)
            {
                MessageBox.Show("Артикул не должен превышать 50 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                ArticulBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(TypeBox.Text))
            {
                MessageBox.Show("Введите тип продукции", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                TypeBox.Focus();
                return false;
            }

            if (TypeBox.Text.Length < 2)
            {
                MessageBox.Show("Тип продукции должен содержать минимум 2 символа", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                TypeBox.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(DescriptionBox.Text) && DescriptionBox.Text.Length > 500)
            {
                MessageBox.Show("Описание не должно превышать 500 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                DescriptionBox.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(MinPriceBox.Text))
            {
                if (!decimal.TryParse(MinPriceBox.Text, out decimal minPrice))
                {
                    MessageBox.Show("Минимальная цена партнера должна быть числом", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    MinPriceBox.Focus();
                    return false;
                }

                if (minPrice < 0)
                {
                    MessageBox.Show("Минимальная цена партнера не может быть отрицательной", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    MinPriceBox.Focus();
                    return false;
                }

                if (minPrice > 10000000)
                {
                    MessageBox.Show("Минимальная цена партнера не может превышать 10 000 000", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    MinPriceBox.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(LengthBox.Text))
            {
                if (!decimal.TryParse(LengthBox.Text, out decimal length))
                {
                    MessageBox.Show("Длина должна быть числом", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    LengthBox.Focus();
                    return false;
                }

                if (length < 0)
                {
                    MessageBox.Show("Длина не может быть отрицательной", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    LengthBox.Focus();
                    return false;
                }

                if (length > 10000)
                {
                    MessageBox.Show("Длина не может превышать 10000 см", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    LengthBox.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(WidthBox.Text))
            {
                if (!decimal.TryParse(WidthBox.Text, out decimal width))
                {
                    MessageBox.Show("Ширина должна быть числом", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    WidthBox.Focus();
                    return false;
                }

                if (width < 0)
                {
                    MessageBox.Show("Ширина не может быть отрицательной", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    WidthBox.Focus();
                    return false;
                }

                if (width > 10000)
                {
                    MessageBox.Show("Ширина не может превышать 10000 см", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    WidthBox.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(HeightBox.Text))
            {
                if (!decimal.TryParse(HeightBox.Text, out decimal height))
                {
                    MessageBox.Show("Высота должна быть числом", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    HeightBox.Focus();
                    return false;
                }

                if (height < 0)
                {
                    MessageBox.Show("Высота не может быть отрицательной", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    HeightBox.Focus();
                    return false;
                }

                if (height > 10000)
                {
                    MessageBox.Show("Высота не может превышать 10000 см", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    HeightBox.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(WeightNetBox.Text))
            {
                if (!decimal.TryParse(WeightNetBox.Text, out decimal weightNet))
                {
                    MessageBox.Show("Вес без упаковки должен быть числом", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    WeightNetBox.Focus();
                    return false;
                }

                if (weightNet < 0)
                {
                    MessageBox.Show("Вес без упаковки не может быть отрицательным", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    WeightNetBox.Focus();
                    return false;
                }

                if (weightNet > 10000)
                {
                    MessageBox.Show("Вес без упаковки не может превышать 10000 кг", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    WeightNetBox.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(WeightGrossBox.Text))
            {
                if (!decimal.TryParse(WeightGrossBox.Text, out decimal weightGross))
                {
                    MessageBox.Show("Вес с упаковкой должен быть числом", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    WeightGrossBox.Focus();
                    return false;
                }

                if (weightGross < 0)
                {
                    MessageBox.Show("Вес с упаковкой не может быть отрицательным", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    WeightGrossBox.Focus();
                    return false;
                }

                if (weightGross > 10000)
                {
                    MessageBox.Show("Вес с упаковкой не может превышать 10000 кг", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    WeightGrossBox.Focus();
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(WeightNetBox.Text) && decimal.TryParse(WeightNetBox.Text, out decimal weightNet))
                {
                    if (weightGross <= weightNet)
                    {
                        MessageBox.Show("Вес с упаковкой должен быть больше веса без упаковки", "Ошибка валидации",
                                      MessageBoxButton.OK, MessageBoxImage.Warning);
                        WeightGrossBox.Focus();
                        return false;
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(TimeProductionBox.Text))
            {
                if (!int.TryParse(TimeProductionBox.Text, out int productionTime))
                {
                    MessageBox.Show("Время производства должно быть целым числом", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    TimeProductionBox.Focus();
                    return false;
                }

                if (productionTime < 1)
                {
                    MessageBox.Show("Время производства должно быть не менее 1 часа", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    TimeProductionBox.Focus();
                    return false;
                }

                if (productionTime > 720) 
                {
                    MessageBox.Show("Время производства не может превышать 720 часов (30 дней)", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    TimeProductionBox.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(CostPriceBox.Text))
            {
                if (!decimal.TryParse(CostPriceBox.Text, out decimal costPrice))
                {
                    MessageBox.Show("Стоимость должна быть числом", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    CostPriceBox.Focus();
                    return false;
                }

                if (costPrice < 0)
                {
                    MessageBox.Show("Стоимость не может быть отрицательной", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    CostPriceBox.Focus();
                    return false;
                }

                if (costPrice > 100000000)
                {
                    MessageBox.Show("Стоимость не может превышать 100 000 000", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    CostPriceBox.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(WorkshopBox.Text) && WorkshopBox.Text.Length > 100)
            {
                MessageBox.Show("Название цеха не должно превышать 100 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                WorkshopBox.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(RequiredWorkersBox.Text))
            {
                if (!int.TryParse(RequiredWorkersBox.Text, out int requiredWorkers))
                {
                    MessageBox.Show("Количество работников должно быть целым числом", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    RequiredWorkersBox.Focus();
                    return false;
                }

                if (requiredWorkers < 1)
                {
                    MessageBox.Show("Количество работников должно быть не менее 1", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    RequiredWorkersBox.Focus();
                    return false;
                }

                if (requiredWorkers > 1000)
                {
                    MessageBox.Show("Количество работников не может превышать 1000", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    RequiredWorkersBox.Focus();
                    return false;
                }
            }

            return true;
        }


        private void ClearForm_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }


        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(SearchBox.Text))
            {
                LoadProduction();
            }
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            LoadProduction();
        }
    }

}
