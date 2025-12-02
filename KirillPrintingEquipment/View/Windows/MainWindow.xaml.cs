using KirillPrintingEquipment.AppData;
using KirillPrintingEquipment.Model;
using System.Windows;
using System.Windows.Controls;

namespace KirillPrintingEquipment
{
    public partial class MainWindow : Window
    {
        private Users CurrentUser;

        public MainWindow(Users User)
        {
            InitializeComponent();
            CurrentUser = User;
            NavigationHelper.MainFrame = MainFrame;
            LoadUserInfo();
            LoadMenu();
        }

        private void LoadUserInfo()
        {
            UserNameTextBlock.Text = CurrentUser.FullName;
            UserRoleTextBlock.Text = CurrentUser.Roles.RoleName;
        }

        private void LoadMenu()
        {
            MenuPanel.Children.Clear();

            if (CurrentUser.Roles.RoleName == "Администратор")
            {
                AddMenuButton("Пользователи", UsersButton_Click);
                AddMenuButton("Оборудование", EquipmentButton_Click);
                AddMenuButton("Категории", CategoriesButton_Click);
                AddMenuButton("Производители", ManufacturersButton_Click);
                AddMenuButton("Клиенты", ClientsButton_Click);
                AddMenuButton("Заказы", OrdersButton_Click);
                AddMenuButton("Отчёты", ReportsButton_Click);
            }
            else if (CurrentUser.Roles.RoleName == "Менеджер")
            {
                AddMenuButton("Заказы", OrdersButton_Click);
                AddMenuButton("Клиенты", ClientsButton_Click);
                AddMenuButton("Каталог оборудования", EquipmentCatalogButton_Click);
            }
            else
            {
                AddMenuButton("Каталог оборудования", EquipmentCatalogButton_Click);
                AddMenuButton("Отчёты", ReportsButton_Click);
            }
        }

        private void AddMenuButton(string Content, RoutedEventHandler ClickHandler)
        {
            Button MenuBtn = new Button()
            {
                Content = Content,
                Style = (Style)FindResource("MenuButton")
            };
            MenuBtn.Click += ClickHandler;
            MenuPanel.Children.Add(MenuBtn);
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new View.Pages.UsersListPage());
        }

        private void EquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new View.Pages.EquipmentListPage());
        }

        private void CategoriesButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new View.Pages.CategoriesPage());
        }

        private void ManufacturersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new View.Pages.ManufacturersPage());
        }

        private void ClientsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new View.Pages.ClientsListPage());
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new View.Pages.OrdersListPage());
        }

        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new View.Pages.ReportsPage());
        }

        private void EquipmentCatalogButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new View.Pages.EquipmentCatalogPage());
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            View.Windows.LoginWindow LoginWin = new View.Windows.LoginWindow();
            LoginWin.Show();
            this.Close();
        }
    }
}