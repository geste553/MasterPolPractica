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
  
    public partial class EmployeeSystem : Window
    {
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=MasterPolDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private DataTable employees;
        private int selectedEmployeeId = -1;

        public EmployeeSystem()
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
                    string query = "SELECT employee.id, employee.fullname,roles.role_name,employee.birth_date,employee.passport_data,employee.bank_details,employee.has_family,employee.health_status" +
                        " FROM employee LEFT JOIN employee_role ON employee.id = employee_role.employee_id"+
                        " LEFT JOIN roles ON employee_role.role_id = roles.id";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    employees = new DataTable();
                    adapter.Fill(employees);

                    EmployeesGrid.ItemsSource = employees.DefaultView;
                    TotalCountText.Text = employees.Rows.Count.ToString();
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



        private void EmployeeGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EmployeesGrid.SelectedItem != null)
            {
                DataRowView selectedRow = (DataRowView)EmployeesGrid.SelectedItem;
                selectedEmployeeId = Convert.ToInt32(selectedRow["Id"]);
                FillForm(selectedRow);
                UpdateStatus($"Выбран сотрудник: {selectedRow["fullname"]}", true);
            }
        }

        private void FillForm(DataRowView row)
        {
            EmployeeID.Text = row["Id"].ToString();
            NameBox.Text = row["fullname"].ToString();


            string role = row["role_name"].ToString();
            bool roleFound = false;
            for (int i = 0; i < RoleComboBox.Items.Count; i++)
            {
                ComboBoxItem item = (ComboBoxItem)RoleComboBox.Items[i];
                if (item.Content.ToString() == role)
                {
                    RoleComboBox.SelectedIndex = i;
                    roleFound = true;
                    break;
                }
            }
            if (!roleFound) RoleComboBox.Text = role;

            string family = row["has_family"].ToString();
            bool familyFound = false;
            for (int i = 0; i < FamilyComboBox.Items.Count; i++)
            {
                ComboBoxItem item = (ComboBoxItem)FamilyComboBox.Items[i];
                if (item.Content.ToString() == family)
                {
                    FamilyComboBox.SelectedIndex = i;
                    familyFound = true;
                    break;
                }
            }
            if (!familyFound) FamilyComboBox.Text = family;

            DateBox.Text = row["birth_date"].ToString();
            PassportBox.Text = row["passport_data"].ToString();
            BankBox.Text = row["bank_details"].ToString();
            HealthBox.Text = row["health_status"].ToString();

        }

        private void ClearForm()
        {
            EmployeeID.Text = "";
            NameBox.Text = "";
            RoleComboBox.SelectedIndex = -1;
            DateBox.Text = "";
            PassportBox.Text = "";
            BankBox.Text = "";
            FamilyComboBox.Text = "";
            HealthBox.Text = "";

            selectedEmployeeId = -1;
            EmployeesGrid.SelectedItem = null;
            UpdateStatus("Форма очищена", true);
        }

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO employee (fullname, birth_date, passport_data, bank_details, has_family, health_status) 
                                   VALUES (@fullname, @birth_date, @passport_data, @bank_details, @has_family, @health_status)";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@fullname", NameBox.Text.Trim());
                    command.Parameters.AddWithValue("@passport_data", string.IsNullOrEmpty(PassportBox.Text) ? (object)DBNull.Value : PassportBox.Text.Trim());
                    command.Parameters.AddWithValue("@has_family", ((ComboBoxItem)FamilyComboBox.SelectedItem).Tag ?? FamilyComboBox.Text);
                    command.Parameters.AddWithValue("@bank_details", string.IsNullOrEmpty(BankBox.Text) ? (object)DBNull.Value : BankBox.Text.Trim());
                    command.Parameters.AddWithValue("@birth_date", string.IsNullOrEmpty(DateBox.Text) ? (object)DBNull.Value : DateTime.Parse(DateBox.Text.Trim()));
                    command.Parameters.AddWithValue("@health_status", string.IsNullOrEmpty(HealthBox.Text) ? (object)DBNull.Value : HealthBox.Text.Trim());
                    command.Parameters.AddWithValue("@role", ((ComboBoxItem)RoleComboBox.SelectedItem).Tag ?? RoleComboBox.Text);
                    


                    command.ExecuteNonQuery();

                    LoadPartners();
                    ClearForm();
                    UpdateStatus("Сотрудник успешно добавлен", true);
                    MessageBox.Show("Новый сотрудник добавлен в систему!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Ошибка при добавлении: {ex.Message}", false);
                MessageBox.Show($"Не удалось добавить сотрудника.\n{ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEmployeeId == -1 && string.IsNullOrEmpty(EmployeeID.Text))
            {
                MessageBox.Show("Выберите сотрудника для редактирования",
                              "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                int id = selectedEmployeeId != -1 ? selectedEmployeeId : int.Parse(EmployeeID.Text);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Employee SET 
                                    fullname = @fullname,
                                    birth_date = @birth_date,
                                    passport_data = @passport_data,
                                    bank_details = @bank_details,
                                    has_family = @has_family,
                                    health_status = @health_status
                                    WHERE id = @id;


                                    DELETE FROM employee_role WHERE employee_id = @id;
 

                                    IF @role_id IS NOT NULL
                                    INSERT INTO employee_role (employee_id, role_id) 
                                    VALUES (@id, @role_id);";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@fullname", NameBox.Text.Trim());
                    command.Parameters.AddWithValue("@role_id", ((ComboBoxItem)RoleComboBox.SelectedItem).Tag ?? RoleComboBox.Text);
                    command.Parameters.AddWithValue("@birth_date", string.IsNullOrEmpty(DateBox.Text) ? (object)DBNull.Value : DateBox.Text.Trim());
                    command.Parameters.AddWithValue("@passport_data", string.IsNullOrEmpty(PassportBox.Text) ? (object)DBNull.Value : PassportBox.Text.Trim());
                    command.Parameters.AddWithValue("@bank_details", string.IsNullOrEmpty(BankBox.Text) ? (object)DBNull.Value : BankBox.Text.Trim());
                    command.Parameters.AddWithValue("@has_family", ((ComboBoxItem)FamilyComboBox.SelectedItem).Tag ?? FamilyComboBox.Text);
                    command.Parameters.AddWithValue("@health_status", string.IsNullOrEmpty(HealthBox.Text) ? (object)DBNull.Value : HealthBox.Text.Trim());
                    
                   


                    command.ExecuteNonQuery();

                    LoadPartners();
                    ClearForm();
                    UpdateStatus("Данные сотрудника обновлены", true);
                    MessageBox.Show("Данные сотрудника успешно обновлены!", "Успех",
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

        private void DeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEmployeeId == -1)
            {
                MessageBox.Show("Выберите сотрудника для удаления",
                              "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string employeeName = "";
            if (EmployeesGrid.SelectedItem != null)
            {
                DataRowView row = (DataRowView)EmployeesGrid.SelectedItem;
                employeeName = row["fullname"].ToString();
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить сотрудника '{employeeName}'?\nЭто действие невозможно отменить.",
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
                        string query = "DELETE FROM Employee WHERE ID = @ID";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@ID", selectedEmployeeId);
                        command.ExecuteNonQuery();

                        LoadPartners();
                        ClearForm();
                        UpdateStatus("Сотрудник удален из системы", true);
                        MessageBox.Show("Сотрудник успешно удален!", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    UpdateStatus($"Ошибка при удалении: {ex.Message}", false);
                    MessageBox.Show($"Не удалось удалить сотрудника.\n{ex.Message}",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите ФИО сотрудника", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            string fullName = NameBox.Text.Trim();

            if (fullName.Length < 5)
            {
                MessageBox.Show("ФИО должно содержать минимум 5 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            if (fullName.Length > 150)
            {
                MessageBox.Show("ФИО не должно превышать 150 символов", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(fullName, @"^[а-яА-Яa-zA-Z\s\-\.]+$"))
            {
                MessageBox.Show("ФИО может содержать только буквы, пробелы, дефисы и точки",
                              "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            string[] nameParts = fullName.Split(new char[] { ' ', '.' }, StringSplitOptions.RemoveEmptyEntries);
            if (nameParts.Length < 2)
            {
                MessageBox.Show("Введите полное ФИО (Фамилию и Имя)", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            for (int i = 0; i < nameParts.Length; i++)
            {
                if (nameParts[i].Length > 0 && !char.IsUpper(nameParts[i][0]))
                {
                    MessageBox.Show("Каждая часть ФИО должна начинаться с заглавной буквы",
                                  "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    NameBox.Focus();
                    return false;
                }
            }

            if (RoleComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите роль сотрудника", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                RoleComboBox.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(DateBox.Text))
            {
                if (!DateTime.TryParse(DateBox.Text, out DateTime birthDate))
                {
                    MessageBox.Show("Введите корректную дату рождения в формате ДД.ММ.ГГГГ",
                                  "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    DateBox.Focus();
                    return false;
                }

                if (birthDate > DateTime.Now)
                {
                    MessageBox.Show("Дата рождения не может быть в будущем", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    DateBox.Focus();
                    return false;
                }

                int age = DateTime.Now.Year - birthDate.Year;
                if (birthDate > DateTime.Now.AddYears(-age)) age--;

                if (age < 14)
                {
                    MessageBox.Show("Сотрудник должен быть не младше 14 лет", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    DateBox.Focus();
                    return false;
                }

                if (age > 100)
                {
                    MessageBox.Show("Некорректная дата рождения (возраст более 100 лет)", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    DateBox.Focus();
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(PassportBox.Text))
            {
                string passport = PassportBox.Text.Trim();

                if (!System.Text.RegularExpressions.Regex.IsMatch(passport, @"^\d{4}\s?\d{6}$|^\d{2}\s?\d{2}\s?\d{6}$"))
                {
                    MessageBox.Show("Введите корректные паспортные данные\nФормат: 1234 567890 или 12 34 567890",
                                  "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    PassportBox.Focus();
                    return false;
                }

                if (passport.Length < 10 || passport.Length > 15)
                {
                    MessageBox.Show("Паспортные данные должны содержать 10-15 символов", "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    PassportBox.Focus();
                    return false;
                }
            }
            else
            {
                MessageBox.Show("Введите паспортные данные сотрудника", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                PassportBox.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(BankBox.Text))
            {
                string bankDetails = BankBox.Text.Trim();

                if (bankDetails.Length < 10)
                {
                    MessageBox.Show("Банковские данные должны содержать минимум 10 символов",
                                  "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    BankBox.Focus();
                    return false;
                }

                if (bankDetails.Length > 100)
                {
                    MessageBox.Show("Банковские данные не должны превышать 100 символов",
                                  "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    BankBox.Focus();
                    return false;
                }

                if (!bankDetails.Any(char.IsDigit))
                {
                    MessageBox.Show("Банковские данные должны содержать номера счетов или БИК",
                                  "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    BankBox.Focus();
                    return false;
                }
            }
            else
            {
                MessageBox.Show("Введите банковские данные сотрудника", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                BankBox.Focus();
                return false;
            }

            if (FamilyComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите семейное положение", "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                FamilyComboBox.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(HealthBox.Text))
            {
                string health = HealthBox.Text.Trim();

                if (health.Length > 200)
                {
                    MessageBox.Show("Информация о здоровье не должна превышать 200 символов",
                                  "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    HealthBox.Focus();
                    return false;
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(health, @"^[а-яА-Яa-zA-Z0-9\s\-\.\,\;\(\)]+$"))
                {
                    MessageBox.Show("Информация о здоровье может содержать буквы, цифры и знаки препинания",
                                  "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    HealthBox.Focus();
                    return false;
                }
            }

            return true;
        }

        private void ClearForm_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }



        private void UpdateStatus(string message, bool isSuccess)
        {
            StatusText.Text = isSuccess ? $"✓ {message}" : $"✗ {message}";
            StatusText.Foreground = isSuccess ?
                (System.Windows.Media.Brush)System.Windows.Application.Current.Resources["#67BA80"] :
                System.Windows.Media.Brushes.Red;
        }

    }


}

