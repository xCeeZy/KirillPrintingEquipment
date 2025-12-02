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
    public partial class ClientsListPage : Page
    {
        public ClientsListPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            List<Clients> ClientsList = App.context.Clients.ToList();
            ClientsDataGrid.ItemsSource = ClientsList;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string SearchText = SearchTextBox.Text.ToLower().Trim();

            List<Clients> FilteredList = new List<Clients>();
            foreach (Clients ClientItem in App.context.Clients.ToList())
            {
                if (ClientItem.ClientName.ToLower().Contains(SearchText) ||
                    ClientItem.ContactPerson.ToLower().Contains(SearchText) ||
                    ClientItem.Phone.Contains(SearchText) ||
                    (ClientItem.Email != null && ClientItem.Email.ToLower().Contains(SearchText)))
                {
                    FilteredList.Add(ClientItem);
                }
            }

            ClientsDataGrid.ItemsSource = FilteredList;
        }

        private void AddClientButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new AddEditClientPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int ClientId = (int)Btn.Tag;
                Clients Client = App.context.Clients.Find(ClientId);
                if (Client != null)
                {
                    NavigationHelper.NavigateTo(new AddEditClientPage(Client));
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int ClientId = (int)Btn.Tag;
                Clients Client = App.context.Clients.Find(ClientId);

                if (Client != null)
                {
                    MessageBoxResult Result = MessageBox.Show(
                        "Вы уверены, что хотите удалить клиента?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (Result == MessageBoxResult.Yes)
                    {
                        App.context.Clients.Remove(Client);
                        App.context.SaveChanges();
                        MessageBox.Show("Клиент удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadData();
                    }
                }
            }
        }
    }
}