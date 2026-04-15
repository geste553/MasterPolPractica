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
    /// Логика взаимодействия для PartnerSystem.xaml
    /// </summary>
    public partial class WarehouseSystem : Window
    {
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=MasterPolDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private DataTable materials;
        private int selectedMaterialId = -1;
        public WarehouseSystem()
        {
            InitializeComponent();
            LoadMaterials();
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {

            this.Close();
        }

        private void LoadMaterials()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT material.id, material.name, material.type, material.unit, material.quantity_per_pack, material.description, material.current_price, material.min_allowed_stock, material_stock.quantity AS quantity" +
                        " FROM material LEFT JOIN material_stock ON material.id = material_stock.material_id";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    materials = new DataTable();
                    adapter.Fill(materials);

                    MaterialsGrid.ItemsSource = materials.DefaultView;
                    TotalCountText.Text = materials.Rows.Count.ToString();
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



        private void MaterialsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MaterialsGrid.SelectedItem != null)
            {
                DataRowView selectedRow = (DataRowView)MaterialsGrid.SelectedItem;
                selectedMaterialId = Convert.ToInt32(selectedRow["Id"]);
                FillForm(selectedRow);
                UpdateStatus($"Выбран материал: {selectedRow["type"]}", true);
            }
        }

        private void FillForm(DataRowView row)
        {
            WarehouseIDBox.Text = row["Id"].ToString();
            NameBox.Text = row["name"].ToString();
            TypeBox.Text = row["type"].ToString();
            UnitBox.Text = row["unit"].ToString();
            QuantityPerPackBox.Text = row["quantity_per_pack"].ToString();
            DescriptionBox.Text = row["description"].ToString();
            CurrentPriceBox.Text = row["current_price"].ToString();
            MinAllowedBox.Text = row["min_allowed_stock"].ToString();
            QuantityBox.Text = row["quantity"].ToString();

        }

        private void ClearForm()
        {
            WarehouseIDBox.Text = "";
            NameBox.Text = "";
            TypeBox.Text = "";
            UnitBox.Text = "";
            QuantityPerPackBox.Text = "";
            DescriptionBox.Text = "";
            CurrentPriceBox.Text = "";
            MinAllowedBox.Text = "";
            QuantityBox.Text = "";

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

                    string query = @"INSERT INTO Material (Name, type, unit, quantity_per_pack, description, current_price, min_allowed_stock) 
                   VALUES (@name, @type, @unit, @quantity_per_pack, @description, @current_price, @min_allowed_stock);
                   SELECT SCOPE_IDENTITY();"; 

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@name", NameBox.Text.Trim());
                    command.Parameters.AddWithValue("@type", string.IsNullOrEmpty(TypeBox.Text) ? (object)DBNull.Value : TypeBox.Text.Trim());
                    command.Parameters.AddWithValue("@unit", string.IsNullOrEmpty(UnitBox.Text) ? (object)DBNull.Value : UnitBox.Text.Trim());
                    command.Parameters.AddWithValue("@quantity_per_pack", string.IsNullOrEmpty(QuantityPerPackBox.Text) ? (object)DBNull.Value : QuantityPerPackBox.Text.Trim());
                    command.Parameters.AddWithValue("@description", string.IsNullOrEmpty(DescriptionBox.Text) ? (object)DBNull.Value : DescriptionBox.Text.Trim());
                    command.Parameters.AddWithValue("@current_price", string.IsNullOrEmpty(CurrentPriceBox.Text) ? (object)DBNull.Value : CurrentPriceBox.Text.Trim());
                    command.Parameters.AddWithValue("@min_allowed_stock", string.IsNullOrEmpty(MinAllowedBox.Text) ? (object)DBNull.Value : MinAllowedBox.Text.Trim());

                    int newMaterialId = Convert.ToInt32(command.ExecuteScalar());

                    string query2 = @"INSERT INTO material_stock (material_id, quantity) 
                   VALUES (@material_id, @quantity)";

                    SqlCommand command2 = new SqlCommand(query2, connection);
                    command2.Parameters.AddWithValue("@material_id", newMaterialId);  
                    command2.Parameters.AddWithValue("@quantity", string.IsNullOrEmpty(QuantityBox.Text) ? 0 : Convert.ToDecimal(QuantityBox.Text));

                    command2.ExecuteNonQuery();

                    LoadMaterials();
                    ClearForm();
                    UpdateStatus("Материал успешно добавлен", true);
                    MessageBox.Show("Новый материал добавлен в систему!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Ошибка при добавлении: {ex.Message}", false);
                MessageBox.Show($"Не удалось добавить материал.\n{ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        private void UpdateMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMaterialId == -1 && string.IsNullOrEmpty(WarehouseID.Text))
            {
                MessageBox.Show("Выберите материал для редактирования",
                              "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                int id = selectedMaterialId != -1 ? selectedMaterialId : int.Parse(WarehouseID.Text);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"UPDATE Material SET 
                       name = @name,
                       type = @type,
                       unit = @unit,
                       quantity_per_pack = @quantity_per_pack,
                       description = @description,
                       current_price = @current_price,
                       min_allowed_stock = @min_allowed_stock
                       WHERE ID = @id";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@name", NameBox.Text.Trim());
                    command.Parameters.AddWithValue("@type", string.IsNullOrEmpty(TypeBox.Text) ? (object)DBNull.Value : TypeBox.Text.Trim());
                    command.Parameters.AddWithValue("@unit", string.IsNullOrEmpty(UnitBox.Text) ? (object)DBNull.Value : UnitBox.Text.Trim());
                    command.Parameters.AddWithValue("@quantity_per_pack", string.IsNullOrEmpty(QuantityPerPackBox.Text) ? (object)DBNull.Value : QuantityPerPackBox.Text.Trim());
                    command.Parameters.AddWithValue("@description", string.IsNullOrEmpty(DescriptionBox.Text) ? (object)DBNull.Value : DescriptionBox.Text.Trim());
                    command.Parameters.AddWithValue("@current_price", string.IsNullOrEmpty(CurrentPriceBox.Text) ? (object)DBNull.Value : CurrentPriceBox.Text.Trim());
                    command.Parameters.AddWithValue("@min_allowed_stock", string.IsNullOrEmpty(MinAllowedBox.Text) ? (object)DBNull.Value : MinAllowedBox.Text.Trim());

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        string query2 = @"UPDATE material_stock 
                            SET quantity = @quantity 
                            WHERE material_id = @material_id";

                        SqlCommand command2 = new SqlCommand(query2, connection);
                        command2.Parameters.AddWithValue("@material_id", id);
                        command2.Parameters.AddWithValue("@quantity", string.IsNullOrEmpty(QuantityBox.Text) ? 0 : Convert.ToDecimal(QuantityBox.Text));
                        command2.ExecuteNonQuery();

                        LoadMaterials();
                        ClearForm();
                        UpdateStatus("Данные материала обновлены", true);
                        MessageBox.Show("Данные материала успешно обновлены!", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Материал не найден!", "Ошибка",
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
            if (selectedMaterialId == -1)
            {
                MessageBox.Show("Выберите материал для удаления",
                              "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string materialName = "";
            if (MaterialsGrid.SelectedItem != null)
            {
                DataRowView row = (DataRowView)MaterialsGrid.SelectedItem;
                materialName = row["type"].ToString();
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить материал '{materialName}'?\nЭто действие невозможно отменить.",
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

                        using (SqlTransaction transaction = connection.BeginTransaction())
                        {
                            try
                            {
                                string deleteStockQuery = "DELETE FROM material_stock WHERE material_id = @ID";
                                SqlCommand stockCommand = new SqlCommand(deleteStockQuery, connection, transaction);
                                stockCommand.Parameters.AddWithValue("@ID", selectedMaterialId);
                                stockCommand.ExecuteNonQuery();

                                string deleteMaterialQuery = "DELETE FROM Material WHERE ID = @ID";
                                SqlCommand materialCommand = new SqlCommand(deleteMaterialQuery, connection, transaction);
                                materialCommand.Parameters.AddWithValue("@ID", selectedMaterialId);
                                int rowsAffected = materialCommand.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    transaction.Commit();
                                    LoadMaterials();
                                    ClearForm();
                                    UpdateStatus("Материал удален из системы", true);
                                    MessageBox.Show("Материал успешно удален!", "Успех",
                                                  MessageBoxButton.OK, MessageBoxImage.Information);
                                }
                                else
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Материал не найден!", "Ошибка",
                                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                                }
                            }
                            catch
                            {
                                transaction.Rollback();
                                throw;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    UpdateStatus($"Ошибка при удалении: {ex.Message}", false);
                    MessageBox.Show($"Не удалось удалить материал.\n{ex.Message}",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название материала", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            string materialName = NameBox.Text.Trim();

            if (materialName.Length < 2)
            {
                MessageBox.Show("Название материала должно содержать минимум 2 символа", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            if (materialName.Length > 100)
            {
                MessageBox.Show("Название материала не должно превышать 100 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(materialName, @"^[а-яА-Яa-zA-Z0-9\s\-\.\(\)]+$"))
            {
                MessageBox.Show("Название материала может содержать буквы, цифры, пробелы, дефисы, точки и скобки",
                              "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(TypeBox.Text))
            {
                MessageBox.Show("Введите тип материала", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                TypeBox.Focus();
                return false;
            }

            string materialType = TypeBox.Text.Trim();

            if (materialType.Length < 2)
            {
                MessageBox.Show("Тип материала должен содержать минимум 2 символа", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                TypeBox.Focus();
                return false;
            }

            if (materialType.Length > 50)
            {
                MessageBox.Show("Тип материала не должен превышать 50 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                TypeBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(UnitBox.Text))
            {
                MessageBox.Show("Введите единицу измерения", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                UnitBox.Focus();
                return false;
            }

            string unit = UnitBox.Text.Trim();

            if (unit.Length < 1 || unit.Length > 20)
            {
                MessageBox.Show("Единица измерения должна содержать от 1 до 20 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                UnitBox.Focus();
                return false;
            }
            string[] validUnits = { "шт", "кг", "г", "т", "л", "мл", "м", "см", "мм", "уп", "кор", "пал" };
            if (!validUnits.Contains(unit.ToLower()) && !System.Text.RegularExpressions.Regex.IsMatch(unit, @"^[а-яА-Яa-zA-Z]+$"))
            {
                var result = MessageBox.Show($"Единица измерения '{unit}' не является стандартной.\nРекомендуемые единицы: {string.Join(", ", validUnits)}\nПродолжить?",
                                            "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    UnitBox.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(QuantityPerPackBox.Text))
            {
                MessageBox.Show("Введите количество в упаковке", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityPerPackBox.Focus();
                return false;
            }

            if (!int.TryParse(QuantityPerPackBox.Text, out int quantityPerPack))
            {
                MessageBox.Show("Количество в упаковке должно быть целым числом", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityPerPackBox.Focus();
                return false;
            }

            if (quantityPerPack <= 0)
            {
                MessageBox.Show("Количество в упаковке должно быть больше 0", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityPerPackBox.Focus();
                return false;
            }

            if (quantityPerPack > 10000)
            {
                MessageBox.Show("Количество в упаковке не может превышать 10 000", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityPerPackBox.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(DescriptionBox.Text))
            {
                string description = DescriptionBox.Text.Trim();

                if (description.Length > 500)
                {
                    MessageBox.Show("Описание не должно превышать 500 символов", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    DescriptionBox.Focus();
                    return false;
                }
            }
            else
            {
                var result = MessageBox.Show("Вы не заполнили описание материала. Продолжить?",
                                            "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    DescriptionBox.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(CurrentPriceBox.Text))
            {
                MessageBox.Show("Введите текущую цену материала", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                CurrentPriceBox.Focus();
                return false;
            }

            if (!decimal.TryParse(CurrentPriceBox.Text, out decimal currentPrice))
            {
                MessageBox.Show("Цена должна быть числом", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                CurrentPriceBox.Focus();
                return false;
            }

            if (currentPrice < 0)
            {
                MessageBox.Show("Цена не может быть отрицательной", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                CurrentPriceBox.Focus();
                return false;
            }

            if (currentPrice > 10000000)
            {
                MessageBox.Show("Цена не может превышать 10 000 000 рублей", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                CurrentPriceBox.Focus();
                return false;
            }

            if (currentPrice < 0.01m && currentPrice > 0)
            {
                var result = MessageBox.Show($"Цена {currentPrice} руб. очень низкая. Возможно, вы ошиблись?\nПродолжить?",
                                            "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    CurrentPriceBox.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(MinAllowedBox.Text))
            {
                MessageBox.Show("Введите минимальное допустимое количество", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                MinAllowedBox.Focus();
                return false;
            }

            if (!int.TryParse(MinAllowedBox.Text, out int minAllowedStock))
            {
                MessageBox.Show("Минимальное допустимое количество должно быть целым числом", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                MinAllowedBox.Focus();
                return false;
            }

            if (minAllowedStock < 0)
            {
                MessageBox.Show("Минимальное допустимое количество не может быть отрицательным", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                MinAllowedBox.Focus();
                return false;
            }

            if (minAllowedStock > 100000)
            {
                MessageBox.Show("Минимальное допустимое количество не может превышать 100 000", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                MinAllowedBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(QuantityBox.Text))
            {
                MessageBox.Show("Введите количество материала на складе", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityBox.Focus();
                return false;
            }

            if (!decimal.TryParse(QuantityBox.Text, out decimal quantity))
            {
                MessageBox.Show("Количество материала должно быть числом", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityBox.Focus();
                return false;
            }

            if (quantity < 0)
            {
                MessageBox.Show("Количество материала не может быть отрицательным", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityBox.Focus();
                return false;
            }

            if (quantity > 1000000)
            {
                MessageBox.Show("Количество материала не может превышать 1 000 000", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityBox.Focus();
                return false;
            }

            if (quantity < minAllowedStock)
            {
                var result = MessageBox.Show($"Внимание! Текущее количество ({quantity}) ниже минимально допустимого ({minAllowedStock}).\nРекомендуется пополнить склад.\nПродолжить?",
                                            "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.No)
                {
                    QuantityBox.Focus();
                    return false;
                }
            }

            if (unit.ToLower() == "шт" && quantity != Math.Floor(quantity))
            {
                var result = MessageBox.Show($"Для единицы измерения '{unit}' количество должно быть целым числом.\nТекущее значение: {quantity}\nОкруглить до {Math.Floor(quantity)}?",
                                            "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    QuantityBox.Text = Math.Floor(quantity).ToString();
                }
                else
                {
                    QuantityBox.Focus();
                    return false;
                }
            }

            int decimalPlaces = BitConverter.GetBytes(decimal.GetBits(quantity)[3])[2];
            if (decimalPlaces > 3 && unit.ToLower() != "кг" && unit.ToLower() != "г" && unit.ToLower() != "л")
            {
                MessageBox.Show($"Количество может содержать не более 3 знаков после запятой для единицы измерения '{unit}'",
                              "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                QuantityBox.Focus();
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
            if (string.IsNullOrEmpty(SearchBox.Text))
            {
                LoadMaterials();
            }
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            LoadMaterials();
        }

        private void UpdateStatus(string message, bool isSuccess)
        {
            StatusText.Text = isSuccess ? $"✓ {message}" : $"✗ {message}";
            StatusText.Foreground = isSuccess ?
                (System.Windows.Media.Brush)System.Windows.Application.Current.Resources["#67BA80"] :
                System.Windows.Media.Brushes.Red;
        }

        private void HistorySales_Click(object sender, RoutedEventArgs e)
        {
            HistorySales history = new HistorySales();
            history.Show();

        }
    }


}

