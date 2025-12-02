using KirillPrintingEquipment.AppData;
using KirillPrintingEquipment.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KirillPrintingEquipment.View.Pages
{
    public partial class UsersListPage : Page
    {
        public UsersListPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            List<Users> UsersList = App.context.Users.ToList();
            UsersDataGrid.ItemsSource = UsersList;
        }

        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new AddEditUserPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int UserId = (int)Btn.Tag;
                Users User = App.context.Users.Find(UserId);
                if (User != null)
                {
                    NavigationHelper.NavigateTo(new AddEditUserPage(User));
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int UserId = (int)Btn.Tag;
                Users User = App.context.Users.Find(UserId);

                if (User != null)
                {
                    MessageBoxResult Result = MessageBox.Show(
                        "Вы уверены, что хотите удалить пользователя?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (Result == MessageBoxResult.Yes)
                    {
                        App.context.Users.Remove(User);
                        App.context.SaveChanges();
                        MessageBox.Show("Пользователь удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadData();
                    }
                }
            }
        }
    }
}