using KirillPrintingEquipment.AppData;
using KirillPrintingEquipment.Model;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace KirillPrintingEquipment.View.Pages
{
    public class OrderItemDetail
    {
        public Equipment Equipment { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public partial class OrderDetailsPage : Page
    {
        private Orders CurrentOrder;

        public OrderDetailsPage(Orders Order)
        {
            InitializeComponent();
            CurrentOrder = Order;
            LoadOrderDetails();
        }

        private void LoadOrderDetails()
        {
            TitleTextBlock.Text = "Детали заказа №" + CurrentOrder.OrderId;
            OrderDateTextBlock.Text = CurrentOrder.OrderDate.ToString("dd.MM.yyyy");
            StatusTextBlock.Text = CurrentOrder.Status;
            ManagerTextBlock.Text = CurrentOrder.Users.FullName;
            TotalAmountTextBlock.Text = CurrentOrder.TotalAmount.ToString("N2");

            ClientNameTextBlock.Text = CurrentOrder.Clients.ClientName;
            ClientPhoneTextBlock.Text = CurrentOrder.Clients.Phone;
            ClientEmailTextBlock.Text = CurrentOrder.Clients.Email;
            DeliveryAddressTextBlock.Text = CurrentOrder.DeliveryAddress;

            if (!string.IsNullOrEmpty(CurrentOrder.Notes))
            {
                NotesTextBlock.Text = "Примечания: " + CurrentOrder.Notes;
            }

            List<OrderItemDetail> ItemsList = new List<OrderItemDetail>();
            foreach (OrderItems Item in CurrentOrder.OrderItems.ToList())
            {
                OrderItemDetail Detail = new OrderItemDetail()
                {
                    Equipment = Item.Equipment,
                    Quantity = Item.Quantity,
                    Price = Item.Price,
                    TotalPrice = Item.Quantity * Item.Price
                };
                ItemsList.Add(Detail);
            }

            OrderItemsDataGrid.ItemsSource = ItemsList;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new OrdersListPage());
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция печати в разработке", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}