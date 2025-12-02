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
    public partial class AddEditClientPage : Page
    {
        private Clients CurrentClient;

        public AddEditClientPage(Clients Client)
        {
            InitializeComponent();
            CurrentClient = Client;
            LoadClientData();
        }

        private void LoadClientData()
        {
            if (CurrentClient != null)
            {
                TitleTextBlock.Text = "Редактирование клиента";
                ClientNameTextBox.Text = CurrentClient.ClientName;
                ContactPersonTextBox.Text = CurrentClient.ContactPerson;
                PhoneTextBox.Text = CurrentClient.Phone;
                EmailTextBox.Text = CurrentClient.Email;
                AddressTextBox.Text = CurrentClient.Address;
            }
            else
            {
                TitleTextBlock.Text = "Добавление клиента";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string ClientName = ClientNameTextBox.Text.Trim();
            string ContactPerson = ContactPersonTextBox.Text.Trim();
            string Phone = PhoneTextBox.Text.Trim();
            string Email = EmailTextBox.Text.Trim();
            string Address = AddressTextBox.Text.Trim();

            if (string.IsNullOrEmpty(ClientName) ||
                string.IsNullOrEmpty(ContactPerson) ||
                string.IsNullOrEmpty(Phone))
            {
                MessageBox.Show("Заполните обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                if (Phone.Length != 11)
                {
                    MessageBox.Show("Телефон должен содержать 11 цифр", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    if (CurrentClient == null)
                    {
                        Clients NewClient = new Clients()
                        {
                            ClientName = ClientName,
                            ContactPerson = ContactPerson,
                            Phone = Phone,
                            Email = Email,
                            Address = Address
                        };

                        App.context.Clients.Add(NewClient);
                        App.context.SaveChanges();
                        MessageBox.Show("Клиент добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        CurrentClient.ClientName = ClientName;
                        CurrentClient.ContactPerson = ContactPerson;
                        CurrentClient.Phone = Phone;
                        CurrentClient.Email = Email;
                        CurrentClient.Address = Address;

                        App.context.SaveChanges();
                        MessageBox.Show("Клиент обновлён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    NavigationHelper.NavigateTo(new ClientsListPage());
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new ClientsListPage());
        }
    }
}