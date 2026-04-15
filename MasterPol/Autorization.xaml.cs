using MasterPol;
using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace MasterPol
{
    public partial class Autorization : Window
    {
        
        string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=MasterPolDB;Integrated Security=True;";

        public Autorization()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;
            string selectedRadioButton = null;

            
            if (rbAdministrator.IsChecked == true)
                selectedRadioButton = "Администратор";
            else if (rbManager.IsChecked == true)
                selectedRadioButton = "Менеджер";
            else if (rbMasterProduction.IsChecked == true)
                selectedRadioButton = "Мастер производства";
            else if (rbAnalytic.IsChecked == true)
                selectedRadioButton = "Аналитик";

           
            if (selectedRadioButton == null)
            {
                MessageBox.Show("Пожалуйста, выберите роль!");
                return;
            }

            
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            
            if (!CheckUserInDatabase(login, password))
            {
                txtPassword.Password = "";
                MessageBox.Show("Неверный логин или пароль!");
                return;
            }

           
            if (!CheckUserRole(login, password, selectedRadioButton))
            {
                MessageBox.Show($"У вас нет роли '{selectedRadioButton}'! Доступ запрещен.");
                return;
            }

            
            MessageBox.Show($"Добро пожаловать! Вы вошли как {selectedRadioButton}");
            MainWindow mainWindow = new MainWindow();
            mainWindow.SetUserRole(selectedRadioButton);
            mainWindow.Show();
            this.Close();
        }

        private bool CheckUserRole(string login, string password, string expectedRole)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM roles r
                JOIN employee_role er ON r.id = er.role_id
                JOIN employee e ON e.id = er.employee_id
                WHERE e.login = @login AND e.password = @password AND r.role_name = @roleName";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", password);
                    command.Parameters.AddWithValue("@roleName", expectedRole.Trim());

                    connection.Open();
                    object result = command.ExecuteScalar();
                    int count = (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при проверке роли: {ex.Message}");
                return false;
            }
        }

        private bool CheckUserInDatabase(string login, string password)
        {
            string query = "SELECT COUNT(*) FROM employee WHERE login = @login AND password = @password";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", password);

                    connection.Open();
                    object result = command.ExecuteScalar();
                    int count = (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}");
                return false;
            }
        }
    }
}