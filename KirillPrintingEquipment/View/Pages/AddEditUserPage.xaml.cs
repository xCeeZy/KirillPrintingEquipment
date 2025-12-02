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
    public partial class AddEditUserPage : Page
    {
        private Users CurrentUser;

        public AddEditUserPage(Users User)
        {
            InitializeComponent();
            CurrentUser = User;
            LoadRoles();
            LoadUserData();
        }

        private void LoadRoles()
        {
            RoleComboBox.SelectedValuePath = "RoleId";
            RoleComboBox.DisplayMemberPath = "RoleName";
            RoleComboBox.ItemsSource = App.context.Roles.ToList();
        }

        private void LoadUserData()
        {
            if (CurrentUser != null)
            {
                TitleTextBlock.Text = "Редактирование пользователя";
                LoginTextBox.Text = CurrentUser.Login;
                PasswordBox.Password = CurrentUser.Password;
                FullNameTextBox.Text = CurrentUser.FullName;
                RoleComboBox.SelectedValue = CurrentUser.RoleId;
            }
            else
            {
                TitleTextBlock.Text = "Добавление пользователя";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string Login = LoginTextBox.Text.Trim();
            string Password = PasswordBox.Password;
            string FullName = FullNameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(Login) ||
                string.IsNullOrEmpty(Password) ||
                string.IsNullOrEmpty(FullName) ||
                RoleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                if (CurrentUser == null)
                {
                    Users NewUser = new Users()
                    {
                        Login = Login,
                        Password = Password,
                        FullName = FullName,
                        RoleId = (int)RoleComboBox.SelectedValue
                    };

                    App.context.Users.Add(NewUser);
                    App.context.SaveChanges();
                    MessageBox.Show("Пользователь добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    CurrentUser.Login = Login;
                    CurrentUser.Password = Password;
                    CurrentUser.FullName = FullName;
                    CurrentUser.RoleId = (int)RoleComboBox.SelectedValue;

                    App.context.SaveChanges();
                    MessageBox.Show("Пользователь обновлён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                NavigationHelper.NavigateTo(new UsersListPage());
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new UsersListPage());
        }
    }
}