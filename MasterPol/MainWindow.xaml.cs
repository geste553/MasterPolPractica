using System.Windows;

namespace MasterPol
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string CurrentUserRole { get; set; }

        public MainWindow()
        {
            InitializeComponent();
        }

        public void SetUserRole(string role)
        {
            CurrentUserRole = role;
            TextBlockRole.Text = $"Роль: {role}";



            ConfigureInterfaceByRole(role);
        }

        private void ConfigureInterfaceByRole(string role)
        {
            switch (role)
            {
                case "Администратор":

                    break;
                case "Менеджер":
                    EmployeeButton.Visibility = Visibility.Collapsed;
                    MaterialsForProductionButton.Visibility = Visibility.Collapsed;
                    WarehouseButton.Visibility = Visibility.Collapsed;
                    break;
                case "Мастер производства":
                    PartnerButton.Visibility = Visibility.Collapsed;
                    ProductionButton.Visibility = Visibility.Collapsed;
                    EmployeeButton.Visibility = Visibility.Collapsed;
                    break;
                case "Аналитик":
                    break;
            }
        }

        private void PartnerButton_Click(object sender, RoutedEventArgs e)
        {
            PartnerSystem partnerSystem = new PartnerSystem();
            partnerSystem.Show();
            
        }


        private void EmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            EmployeeSystem employee = new EmployeeSystem();
            employee.Show();
            
        }

        private void ProductionButton_Click(object sender, RoutedEventArgs e)
        {
            ProductionSystem production = new ProductionSystem();
            production.Show();
        }

        private void Warehouse_Click(object sender, RoutedEventArgs e)
        {
            WarehouseSystem warehouse = new WarehouseSystem();
            warehouse.Show();
        }

        private void MaterialForProductionButton_Click(object sender, RoutedEventArgs e)
        {
            MaterialsForProduction materialsForProduction = new MaterialsForProduction();
            materialsForProduction.Show();
        }

       

        private void MainWindow1_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Autorization autorization = new Autorization();
            autorization.Show();
            
        }
    }
}
