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
    public class CategoryReportItem
    {
        public string CategoryName { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class TopEquipmentItem
    {
        public string EquipmentName { get; set; }
        public string CategoryName { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class ClientStatsItem
    {
        public string ClientName { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();
            StartDatePicker.SelectedDate = DateTime.Now.AddMonths(-1);
            EndDatePicker.SelectedDate = DateTime.Now;
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите период", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                DateTime StartDate = StartDatePicker.SelectedDate.Value;
                DateTime EndDate = EndDatePicker.SelectedDate.Value;

                if (StartDate > EndDate)
                {
                    MessageBox.Show("Дата начала не может быть больше даты окончания", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    GenerateCategoryReport(StartDate, EndDate);
                    GenerateTopEquipmentReport(StartDate, EndDate);
                    GenerateClientStatsReport(StartDate, EndDate);
                }
            }
        }

        private void GenerateCategoryReport(DateTime StartDate, DateTime EndDate)
        {
            List<Orders> FilteredOrders = new List<Orders>();
            foreach (Orders OrderItem in App.context.Orders.ToList())
            {
                if (OrderItem.OrderDate >= StartDate && OrderItem.OrderDate <= EndDate)
                {
                    FilteredOrders.Add(OrderItem);
                }
            }

            Dictionary<int, CategoryReportItem> CategoryStats = new Dictionary<int, CategoryReportItem>();

            foreach (Orders Order in FilteredOrders)
            {
                foreach (OrderItems Item in Order.OrderItems.ToList())
                {
                    int CategoryId = Item.Equipment.CategoryId;
                    decimal ItemTotal = Item.Quantity * Item.Price;

                    if (CategoryStats.ContainsKey(CategoryId))
                    {
                        CategoryStats[CategoryId].OrderCount++;
                        CategoryStats[CategoryId].TotalAmount += ItemTotal;
                    }
                    else
                    {
                        CategoryReportItem NewItem = new CategoryReportItem()
                        {
                            CategoryName = Item.Equipment.EquipmentCategories.CategoryName,
                            OrderCount = 1,
                            TotalAmount = ItemTotal
                        };
                        CategoryStats[CategoryId] = NewItem;
                    }
                }
            }

            List<CategoryReportItem> ReportList = new List<CategoryReportItem>();
            foreach (CategoryReportItem Item in CategoryStats.Values)
            {
                ReportList.Add(Item);
            }

            CategoryReportDataGrid.ItemsSource = ReportList;
        }

        private void GenerateTopEquipmentReport(DateTime StartDate, DateTime EndDate)
        {
            List<Orders> FilteredOrders = new List<Orders>();
            foreach (Orders OrderItem in App.context.Orders.ToList())
            {
                if (OrderItem.OrderDate >= StartDate && OrderItem.OrderDate <= EndDate)
                {
                    FilteredOrders.Add(OrderItem);
                }
            }

            Dictionary<int, TopEquipmentItem> EquipmentStats = new Dictionary<int, TopEquipmentItem>();

            foreach (Orders Order in FilteredOrders)
            {
                foreach (OrderItems Item in Order.OrderItems.ToList())
                {
                    int EquipmentId = Item.EquipmentId;
                    decimal ItemTotal = Item.Quantity * Item.Price;

                    if (EquipmentStats.ContainsKey(EquipmentId))
                    {
                        EquipmentStats[EquipmentId].TotalQuantity += Item.Quantity;
                        EquipmentStats[EquipmentId].TotalAmount += ItemTotal;
                    }
                    else
                    {
                        TopEquipmentItem NewItem = new TopEquipmentItem()
                        {
                            EquipmentName = Item.Equipment.EquipmentName,
                            CategoryName = Item.Equipment.EquipmentCategories.CategoryName,
                            TotalQuantity = Item.Quantity,
                            TotalAmount = ItemTotal
                        };
                        EquipmentStats[EquipmentId] = NewItem;
                    }
                }
            }

            List<TopEquipmentItem> ReportList = new List<TopEquipmentItem>();
            foreach (TopEquipmentItem Item in EquipmentStats.Values)
            {
                ReportList.Add(Item);
            }

            List<TopEquipmentItem> SortedList = ReportList.OrderByDescending(x => x.TotalAmount).ToList();
            TopEquipmentDataGrid.ItemsSource = SortedList;
        }

        private void GenerateClientStatsReport(DateTime StartDate, DateTime EndDate)
        {
            List<Orders> FilteredOrders = new List<Orders>();
            foreach (Orders OrderItem in App.context.Orders.ToList())
            {
                if (OrderItem.OrderDate >= StartDate && OrderItem.OrderDate <= EndDate)
                {
                    FilteredOrders.Add(OrderItem);
                }
            }

            Dictionary<int, ClientStatsItem> ClientStats = new Dictionary<int, ClientStatsItem>();

            foreach (Orders Order in FilteredOrders)
            {
                int ClientId = Order.ClientId;

                if (ClientStats.ContainsKey(ClientId))
                {
                    ClientStats[ClientId].OrderCount++;
                    ClientStats[ClientId].TotalAmount += Order.TotalAmount;
                }
                else
                {
                    ClientStatsItem NewItem = new ClientStatsItem()
                    {
                        ClientName = Order.Clients.ClientName,
                        OrderCount = 1,
                        TotalAmount = Order.TotalAmount
                    };
                    ClientStats[ClientId] = NewItem;
                }
            }

            List<ClientStatsItem> ReportList = new List<ClientStatsItem>();
            foreach (ClientStatsItem Item in ClientStats.Values)
            {
                ReportList.Add(Item);
            }

            List<ClientStatsItem> SortedList = ReportList.OrderByDescending(x => x.TotalAmount).ToList();
            ClientStatsDataGrid.ItemsSource = SortedList;
        }
    }
}