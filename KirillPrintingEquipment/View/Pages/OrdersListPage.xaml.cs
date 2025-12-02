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
    public partial class OrdersListPage : Page
    {
        public OrdersListPage()
        {
            InitializeComponent();
            LoadStatuses();
            LoadData();
        }

        private void LoadStatuses()
        {
            List<string> StatusList = new List<string>()
            {
                "Все статусы",
                "Новый",
                "В обработке",
                "Доставляется",
                "Завершён",
                "Отменён"
            };

            StatusFilterComboBox.ItemsSource = StatusList;
            StatusFilterComboBox.SelectedIndex = 0;
        }

        private void LoadData()
        {
            List<Orders> OrdersList = App.context.Orders.ToList();
            OrdersDataGrid.ItemsSource = OrdersList;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterData();
        }

        private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterData();
        }

        private void FilterData()
        {
            string SearchText = SearchTextBox.Text.ToLower().Trim();
            string StatusFilter = StatusFilterComboBox.SelectedItem?.ToString();

            List<Orders> FilteredList = new List<Orders>();
            foreach (Orders OrderItem in App.context.Orders.ToList())
            {
                bool MatchesSearch = OrderItem.Clients.ClientName.ToLower().Contains(SearchText) ||
                                    OrderItem.Users.FullName.ToLower().Contains(SearchText) ||
                                    OrderItem.OrderId.ToString().Contains(SearchText);

                bool MatchesStatus = StatusFilter == "Все статусы" || OrderItem.Status == StatusFilter;

                if (MatchesSearch && MatchesStatus)
                {
                    FilteredList.Add(OrderItem);
                }
            }

            OrdersDataGrid.ItemsSource = FilteredList;
        }

        private void CreateOrderButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new CreateOrderPage());
        }

        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int OrderId = (int)Btn.Tag;
                Orders Order = App.context.Orders.Find(OrderId);
                if (Order != null)
                {
                    NavigationHelper.NavigateTo(new OrderDetailsPage(Order));
                }
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int OrderId = (int)Btn.Tag;
                Orders Order = App.context.Orders.Find(OrderId);
                if (Order != null)
                {
                    NavigationHelper.NavigateTo(new CreateOrderPage(Order));
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int OrderId = (int)Btn.Tag;
                Orders Order = App.context.Orders.Find(OrderId);

                if (Order != null)
                {
                    MessageBoxResult Result = MessageBox.Show(
                        "Вы уверены, что хотите удалить заказ?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (Result == MessageBoxResult.Yes)
                    {
                        foreach (OrderItems Item in Order.OrderItems.ToList())
                        {
                            App.context.OrderItems.Remove(Item);
                        }

                        App.context.Orders.Remove(Order);
                        App.context.SaveChanges();
                        MessageBox.Show("Заказ удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadData();
                    }
                }
            }
        }
    }
}