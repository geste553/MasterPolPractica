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
    public partial class MaterialsForProduction : Window
    {
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=MasterPolDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private DataTable productMaterials;
        private int selectedProductId = -1;
        private int selectedMaterialId = -1;

        public MaterialsForProduction()
        {
            InitializeComponent();
            LoadProductMaterials();
            LoadProductComboBox();
            LoadMaterialComboBox();
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

       
        private void LoadProductMaterials()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 
                                    pm.product_id,
                                    pm.material_id,
                                    pm.quantity_per_unit,
                                    p.description AS product_name,
                                    m.name AS material_name
                                FROM product_material pm
                                LEFT JOIN product p ON pm.product_id = p.id
                                LEFT JOIN material m ON pm.material_id = m.id
                                ORDER BY p.name, m.name";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    productMaterials = new DataTable();
                    adapter.Fill(productMaterials);

                    MaterialsGrid.ItemsSource = productMaterials.DefaultView;
                    TotalCountText.Text = productMaterials.Rows.Count.ToString();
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

        private void LoadProductComboBox()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT id, description FROM product ORDER BY name";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable productsTable = new DataTable();
                    adapter.Fill(productsTable);

                    ProductComboBox.DisplayMemberPath = "description";
                    ProductComboBox.SelectedValuePath = "id";
                    ProductComboBox.ItemsSource = productsTable.DefaultView;
                    ProductComboBox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка продуктов: {ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void LoadMaterialComboBox()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT id, name FROM material ORDER BY name";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable materialsTable = new DataTable();
                    adapter.Fill(materialsTable);

                    MaterialComboBox.DisplayMemberPath = "name";
                    MaterialComboBox.SelectedValuePath = "id";
                    MaterialComboBox.ItemsSource = materialsTable.DefaultView;
                    MaterialComboBox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка материалов: {ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void ProductionGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MaterialsGrid.SelectedItem != null)
            {
                DataRowView selectedRow = (DataRowView)MaterialsGrid.SelectedItem;
                selectedProductId = Convert.ToInt32(selectedRow["product_id"]);
                selectedMaterialId = Convert.ToInt32(selectedRow["material_id"]);

                ProductIdBox.Text = selectedRow["product_id"].ToString();
                MaterialIdBox.Text = selectedRow["material_id"].ToString();
                QuantityPerProductBox.Text = selectedRow["quantity_per_unit"].ToString();

                ProductComboBox.SelectedValue = selectedProductId;
                MaterialComboBox.SelectedValue = selectedMaterialId;

                UpdateStatus($"Выбрана связь: {selectedRow["product_name"]} - {selectedRow["material_name"]}", true);
            }
        }

        private void ClearForm()
        {
            ProductIdBox.Text = "";
            MaterialIdBox.Text = "";
            QuantityPerProductBox.Text = "";

            ProductComboBox.SelectedIndex = -1;
            MaterialComboBox.SelectedIndex = -1;

            selectedProductId = -1;
            selectedMaterialId = -1;
            MaterialsGrid.SelectedItem = null;
            UpdateStatus("Форма очищена", true);
        }

        private void AddMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    
                    string checkQuery = @"SELECT * FROM product_material 
                                        WHERE product_id = @product_id AND material_id = @material_id";
                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                    checkCommand.Parameters.AddWithValue("@product_id", Convert.ToInt32(ProductComboBox.SelectedValue));
                    checkCommand.Parameters.AddWithValue("@material_id", Convert.ToInt32(MaterialComboBox.SelectedValue));

                    int exists = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (exists > 0)
                    {
                        MessageBox.Show("Такая связь продукта и материала уже существует!",
                                      "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string query = @"INSERT INTO product_material (product_id, material_id, quantity_per_unit) 
                                   VALUES (@product_id, @material_id, @quantity_per_unit)";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@product_id", Convert.ToInt32(ProductComboBox.SelectedValue));
                    command.Parameters.AddWithValue("@material_id", Convert.ToInt32(MaterialComboBox.SelectedValue));
                    command.Parameters.AddWithValue("@quantity_per_unit", Convert.ToDecimal(QuantityPerProductBox.Text));

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        LoadProductMaterials();
                        ClearForm();
                        UpdateStatus("Связь успешно добавлена", true);
                        MessageBox.Show("Новая связь добавлена в систему!", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Ошибка при добавлении: {ex.Message}", false);
                MessageBox.Show($"Не удалось добавить связь.\n{ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProductId == -1 || selectedMaterialId == -1)
            {
                MessageBox.Show("Выберите связь для редактирования",
                              "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"UPDATE product_material SET 
                                   quantity_per_unit = @quantity_per_unit
                                   WHERE product_id = @product_id AND material_id = @material_id";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@product_id", selectedProductId);
                    command.Parameters.AddWithValue("@material_id", selectedMaterialId);
                    command.Parameters.AddWithValue("@quantity_per_unit", Convert.ToDecimal(QuantityPerProductBox.Text));

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        LoadProductMaterials();
                        ClearForm();
                        UpdateStatus("Данные связи обновлены", true);
                        MessageBox.Show("Данные связи успешно обновлены!", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Связь не найдена!", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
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
            if (selectedProductId == -1 || selectedMaterialId == -1)
            {
                MessageBox.Show("Выберите связь для удаления",
                              "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

           
            string productName = "";
            string materialName = "";

            if (MaterialsGrid.SelectedItem != null)
            {
                DataRowView row = (DataRowView)MaterialsGrid.SelectedItem;
                productName = row["product_name"].ToString();
                materialName = row["material_name"].ToString();
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить связь:\nПродукт: '{productName}'\nМатериал: '{materialName}'?\nЭто действие невозможно отменить.",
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

                        string deleteQuery = "DELETE FROM product_material WHERE product_id = @product_id AND material_id = @material_id";
                        SqlCommand command = new SqlCommand(deleteQuery, connection);
                        command.Parameters.AddWithValue("@product_id", selectedProductId);
                        command.Parameters.AddWithValue("@material_id", selectedMaterialId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            LoadProductMaterials();
                            ClearForm();
                            UpdateStatus("Связь удалена из системы", true);
                            MessageBox.Show("Связь успешно удалена!", "Успех",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            MessageBox.Show("Связь не найдена!", "Ошибка",
                                          MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    UpdateStatus($"Ошибка при удалении: {ex.Message}", false);
                    MessageBox.Show($"Не удалось удалить связь.\n{ex.Message}",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private bool ValidateForm()
        {
            if (ProductComboBox.SelectedValue == null || ProductComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите продукт из списка", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                ProductComboBox.Focus();
                return false;
            }

            if (MaterialComboBox.SelectedValue == null || MaterialComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите материал из списка", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                MaterialComboBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(QuantityPerProductBox.Text))
            {
                MessageBox.Show("Введите количество материала на единицу продукта", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityPerProductBox.Focus();
                return false;
            }

            if (!decimal.TryParse(QuantityPerProductBox.Text, out decimal quantity))
            {
                MessageBox.Show("Количество должно быть числом", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityPerProductBox.Focus();
                return false;
            }

            if (quantity <= 0)
            {
                MessageBox.Show("Количество материала должно быть больше 0", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityPerProductBox.Focus();
                return false;
            }

            if (quantity > 1000000)
            {
                MessageBox.Show("Количество материала не может превышать 1 000 000 единиц", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityPerProductBox.Focus();
                return false;
            }

            if (quantity < 0.001m && quantity > 0)
            {
                var result = MessageBox.Show("Вы указали очень маленькое количество (меньше 0.001).\nВозможно, вы хотели указать другое значение?\nПродолжить?",
                                            "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    QuantityPerProductBox.Focus();
                    return false;
                }
            }

            int decimalPlaces = BitConverter.GetBytes(decimal.GetBits(quantity)[3])[2];
            if (decimalPlaces > 3)
            {
                MessageBox.Show("Количество может содержать не более 3 знаков после запятой", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityPerProductBox.Focus();
                return false;
            }

            if (ProductComboBox.SelectedValue.ToString() == MaterialComboBox.SelectedValue.ToString())
            {
                MessageBox.Show("Продукт и материал не могут быть одним и тем же", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                MaterialComboBox.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (productMaterials != null)
            {
                string searchText = SearchBox.Text.ToLower();
                DataView dv = productMaterials.DefaultView;

                if (string.IsNullOrEmpty(searchText))
                {
                    dv.RowFilter = "";
                }
                else
                {
                    dv.RowFilter = $"product_name LIKE '%{searchText}%' OR material_name LIKE '%{searchText}%'";
                }

                TotalCountText.Text = dv.Count.ToString();
                UpdateStatus($"Найдено записей: {dv.Count}", true);
            }
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            LoadProductMaterials();
        }

        private void UpdateStatus(string message, bool isSuccess)
        {
            StatusText.Text = isSuccess ? $"✓ {message}" : $"✗ {message}";
            StatusText.Foreground = isSuccess ?
                (Brush)Application.Current.Resources["#67BA80"] :
                Brushes.Red;
        }

        private void HistorySales_Click(object sender, RoutedEventArgs e)
        {
            HistorySales history = new HistorySales();
            history.Show();
        }
    }
}