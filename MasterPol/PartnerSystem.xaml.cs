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
    public partial class PartnerSystem : Window
    {
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=MasterPolDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private DataTable partners;
        private int selectedPartnerId = -1;
        public PartnerSystem()
        {
            InitializeComponent();
            LoadPartners();
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            
            this.Close();
        }

        private void LoadPartners()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT partner.id, partner_type.name AS type_name,partner.name AS partner_name,partner.legal_address,partner.inn,partner.director_fullname,partner.rating,"+
                        "partner.phone,partner.email FROM partner LEFT JOIN partner_type ON partner.type_id = partner_type.id ORDER BY partner.name;";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    partners = new DataTable();
                    adapter.Fill(partners);

                    PartnersGrid.ItemsSource = partners.DefaultView;
                    TotalCountText.Text = partners.Rows.Count.ToString();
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

        

        private void PartnersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PartnersGrid.SelectedItem != null)
            {
                DataRowView selectedRow = (DataRowView)PartnersGrid.SelectedItem;
                selectedPartnerId = Convert.ToInt32(selectedRow["Id"]);
                FillForm(selectedRow);
                UpdateStatus($"Выбран партнер: {selectedRow["partner_name"]}", true);
            }
        }

        private void FillForm(DataRowView row)
        {
            PartnerID.Text = row["Id"].ToString();
            NameBox.Text = row["partner_name"].ToString();

            
            string type = row["type_name"].ToString();
            bool typeFound = false;
            for (int i = 0; i < TypeBox.Items.Count; i++)
            {
                ComboBoxItem item = (ComboBoxItem)TypeBox.Items[i];
                if (item.Content.ToString() == type)
                {
                    TypeBox.SelectedIndex = i;
                    typeFound = true;
                    break;
                }
            }
            if (!typeFound) TypeBox.Text = type;

            AddressBox.Text = row["legal_address"].ToString();
            INNBox.Text = row["INN"].ToString();
            PhoneBox.Text = row["Phone"].ToString();
            EmailBox.Text = row["Email"].ToString();
            DirectorBox.Text = row["partner_name"].ToString();
            RatingBox.Text = row["Rating"].ToString();
            
        }

        private void ClearForm()
        {
            PartnerID.Text = "";
            NameBox.Text = "";
            TypeBox.SelectedIndex = -1;
            INNBox.Text = "";
            PhoneBox.Text = "";
            EmailBox.Text = "";
            AddressBox.Text = "";
            DirectorBox.Text = "";
            RatingBox.Text = "";
            
            selectedPartnerId = -1;
            PartnersGrid.SelectedItem = null;
            UpdateStatus("Форма очищена", true);
        }

        private void AddPartner_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Partner (Name, type_id, INN, Phone, Email, legal_address, director_fullname, Rating) 
                                   VALUES (@Name, @Type, @INN, @Phone, @Email, @Address, @DirectorName, @Rating)";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Name", NameBox.Text.Trim());
                    command.Parameters.AddWithValue("@Type", ((ComboBoxItem)TypeBox.SelectedItem).Tag ?? TypeBox.Text);
                    command.Parameters.AddWithValue("@INN", string.IsNullOrEmpty(INNBox.Text) ? (object)DBNull.Value : INNBox.Text.Trim());
                    command.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(PhoneBox.Text) ? (object)DBNull.Value : PhoneBox.Text.Trim());
                    command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(EmailBox.Text) ? (object)DBNull.Value : EmailBox.Text.Trim());
                    command.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(AddressBox.Text) ? (object)DBNull.Value : AddressBox.Text.Trim());
                    command.Parameters.AddWithValue("@DirectorName", string.IsNullOrEmpty(DirectorBox.Text) ? (object)DBNull.Value : DirectorBox.Text.Trim());
                    command.Parameters.AddWithValue("@Rating", string.IsNullOrEmpty(RatingBox.Text) ? (object)DBNull.Value : int.Parse(RatingBox.Text));
                    

                    command.ExecuteNonQuery();

                    LoadPartners();
                    ClearForm();
                    UpdateStatus("Партнер успешно добавлен", true);
                    MessageBox.Show("Новый партнер добавлен в систему!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Ошибка при добавлении: {ex.Message}", false);
                MessageBox.Show($"Не удалось добавить партнера.\n{ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdatePartner_Click(object sender, RoutedEventArgs e)
        {
            if (selectedPartnerId == -1 && string.IsNullOrEmpty(PartnerID.Text))
            {
                MessageBox.Show("Выберите партнера для редактирования",
                              "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                int id = selectedPartnerId != -1 ? selectedPartnerId : int.Parse(PartnerID.Text);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Partner SET 
                                   Name = @name,
                                   type_id = @type_id,
                                   INN = @inn,
                                   Phone = @phone,
                                   Email = @email,
                                   legal_address = @legal_address,
                                   director_fullname = @director_fullname,
                                   Rating = @rating
                                   WHERE ID = @id";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@name", NameBox.Text.Trim());
                    command.Parameters.AddWithValue("@type_id", ((ComboBoxItem)TypeBox.SelectedItem).Tag ?? TypeBox.Text);
                    command.Parameters.AddWithValue("@inn", string.IsNullOrEmpty(INNBox.Text) ? (object)DBNull.Value : INNBox.Text.Trim());
                    command.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(PhoneBox.Text) ? (object)DBNull.Value : PhoneBox.Text.Trim());
                    command.Parameters.AddWithValue("@email", string.IsNullOrEmpty(EmailBox.Text) ? (object)DBNull.Value : EmailBox.Text.Trim());
                    command.Parameters.AddWithValue("@legal_address", string.IsNullOrEmpty(AddressBox.Text) ? (object)DBNull.Value : AddressBox.Text.Trim());
                    command.Parameters.AddWithValue("@director_fullname", string.IsNullOrEmpty(DirectorBox.Text) ? (object)DBNull.Value : DirectorBox.Text.Trim());
                    command.Parameters.AddWithValue("@rating", string.IsNullOrEmpty(RatingBox.Text) ? (object)DBNull.Value : int.Parse(RatingBox.Text));
                    

                    command.ExecuteNonQuery();

                    LoadPartners();
                    ClearForm();
                    UpdateStatus("Данные партнера обновлены", true);
                    MessageBox.Show("Данные партнера успешно обновлены!", "Успех",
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
                MessageBox.Show("Выберите партнера для удаления",
                              "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string partnerName = "";
            if (PartnersGrid.SelectedItem != null)
            {
                DataRowView row = (DataRowView)PartnersGrid.SelectedItem;
                partnerName = row["partner_name"].ToString();
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить партнера '{partnerName}'?\nЭто действие невозможно отменить.",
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
                        string query = "DELETE FROM Partner WHERE ID = @ID";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@ID", selectedPartnerId);
                        command.ExecuteNonQuery();

                        LoadPartners();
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
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название организации", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            if (NameBox.Text.Length < 2)
            {
                MessageBox.Show("Название организации должно содержать минимум 2 символа", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            if (NameBox.Text.Length > 200)
            {
                MessageBox.Show("Название организации не должно превышать 200 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            if (TypeBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите тип партнера", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                TypeBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(INNBox.Text))
            {
                MessageBox.Show("Введите ИНН организации", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                INNBox.Focus();
                return false;
            }

            string inn = INNBox.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(inn, @"^\d{10}$|^\d{12}$"))
            {
                MessageBox.Show("ИНН должен содержать 10 или 12 цифр", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                INNBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(PhoneBox.Text))
            {
                MessageBox.Show("Введите номер телефона", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                PhoneBox.Focus();
                return false;
            }

            string phone = PhoneBox.Text.Trim();
            string digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
            if (digitsOnly.Length < 10 || digitsOnly.Length > 12)
            {
                MessageBox.Show("Введите корректный номер телефона (10-12 цифр)\nПримеры: +7 (999) 123-45-67, 8-999-123-45-67",
                              "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                PhoneBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                MessageBox.Show("Введите email организации", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                EmailBox.Focus();
                return false;
            }

            string email = EmailBox.Text.Trim();
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                if (addr.Address != email)
                {
                    throw new Exception();
                }
            }
            catch
            {
                MessageBox.Show("Введите корректный email адрес\nПример: partner@company.ru",
                              "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                EmailBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(AddressBox.Text))
            {
                MessageBox.Show("Введите юридический адрес", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                AddressBox.Focus();
                return false;
            }

            if (AddressBox.Text.Length < 10)
            {
                MessageBox.Show("Адрес должен содержать минимум 10 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                AddressBox.Focus();
                return false;
            }

            if (AddressBox.Text.Length > 500)
            {
                MessageBox.Show("Адрес не должен превышать 500 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                AddressBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(DirectorBox.Text))
            {
                MessageBox.Show("Введите ФИО директора", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                DirectorBox.Focus();
                return false;
            }

            string director = DirectorBox.Text.Trim();
            if (director.Length < 5)
            {
                MessageBox.Show("ФИО директора должно содержать минимум 5 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                DirectorBox.Focus();
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(director, @"^[а-яА-Яa-zA-Z\s\-\.]+$"))
            {
                MessageBox.Show("ФИО директора может содержать только буквы, пробелы, дефисы и точки",
                              "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                DirectorBox.Focus();
                return false;
            }

            string[] nameParts = director.Split(new char[] { ' ', '.' }, StringSplitOptions.RemoveEmptyEntries);
            if (nameParts.Length < 2)
            {
                MessageBox.Show("Введите полное ФИО директора (Фамилию и Имя)", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                DirectorBox.Focus();
                return false;
            }

            if (!string.IsNullOrEmpty(RatingBox.Text))
            {
                if (!int.TryParse(RatingBox.Text, out int rating))
                {
                    MessageBox.Show("Рейтинг должен быть целым числом", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    RatingBox.Focus();
                    return false;
                }

                if (rating < 1 || rating > 10)
                {
                    MessageBox.Show("Рейтинг должен быть числом от 1 до 10", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    RatingBox.Focus();
                    return false;
                }
            }
            else
            {
                RatingBox.Text = "5";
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
                LoadPartners();
            }
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            LoadPartners();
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

