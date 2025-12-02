using KirillPrintingEquipment.AppData;
using KirillPrintingEquipment.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace KirillPrintingEquipment.View.Pages
{
    public class OrderItemPresentation
    {
        public Equipment Equipment { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public partial class CreateOrderPage : Page
    {
        private Orders CurrentOrder;
        private List<OrderItemPresentation> OrderItemsList;

        public CreateOrderPage(Orders Order = null)
        {
            InitializeComponent();
            CurrentOrder = Order;
            OrderItemsList = new List<OrderItemPresentation>();
            LoadClients();
            LoadEquipment();
            LoadStatuses();
            LoadOrderData();
        }

        private void LoadClients()
        {
            ClientComboBox.SelectedValuePath = "ClientId";
            ClientComboBox.DisplayMemberPath = "ClientName";
            ClientComboBox.ItemsSource = App.context.Clients.ToList();
        }

        private void LoadEquipment()
        {
            EquipmentComboBox.SelectedValuePath = "EquipmentId";
            EquipmentComboBox.DisplayMemberPath = "EquipmentName";
            EquipmentComboBox.ItemsSource = App.context.Equipment.ToList();
        }

        private void LoadStatuses()
        {
            List<string> StatusList = new List<string>()
            {
                "Новый",
                "В обработке",
                "Доставляется",
                "Завершён",
                "Отменён"
            };

            StatusComboBox.ItemsSource = StatusList;
            StatusComboBox.SelectedIndex = 0;
        }

        private void LoadOrderData()
        {
            if (CurrentOrder != null)
            {
                TitleTextBlock.Text = "Редактирование заказа";
                ClientComboBox.SelectedValue = CurrentOrder.ClientId;
                OrderDatePicker.SelectedDate = CurrentOrder.OrderDate;
                StatusComboBox.SelectedItem = CurrentOrder.Status;
                DeliveryAddressTextBox.Text = CurrentOrder.DeliveryAddress;
                NotesTextBox.Text = CurrentOrder.Notes;

                foreach (OrderItems Item in CurrentOrder.OrderItems.ToList())
                {
                    OrderItemPresentation Presentation = new OrderItemPresentation()
                    {
                        Equipment = Item.Equipment,
                        Quantity = Item.Quantity,
                        Price = Item.Price,
                        TotalPrice = Item.Quantity * Item.Price
                    };
                    OrderItemsList.Add(Presentation);
                }

                UpdateOrderItemsGrid();
            }
            else
            {
                TitleTextBlock.Text = "Создание заказа";
                OrderDatePicker.SelectedDate = DateTime.Now;
            }
        }

        private void EquipmentComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EquipmentComboBox.SelectedItem != null)
            {
                Equipment SelectedEquipment = EquipmentComboBox.SelectedItem as Equipment;
                QuantityTextBox.Text = "1";
            }
        }

        private void AddItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (EquipmentComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите оборудование", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                Equipment SelectedEquipment = EquipmentComboBox.SelectedItem as Equipment;
                int Quantity = int.Parse(QuantityTextBox.Text);

                if (Quantity <= 0)
                {
                    MessageBox.Show("Количество должно быть больше нуля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    if (Quantity > SelectedEquipment.StockQuantity)
                    {
                        MessageBox.Show("Недостаточно товара на складе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        OrderItemPresentation ExistingItem = null;
                        foreach (OrderItemPresentation Item in OrderItemsList)
                        {
                            if (Item.Equipment.EquipmentId == SelectedEquipment.EquipmentId)
                            {
                                ExistingItem = Item;
                            }
                        }

                        if (ExistingItem != null)
                        {
                            ExistingItem.Quantity += Quantity;
                            ExistingItem.TotalPrice = ExistingItem.Quantity * ExistingItem.Price;
                        }
                        else
                        {
                            OrderItemPresentation NewItem = new OrderItemPresentation()
                            {
                                Equipment = SelectedEquipment,
                                Quantity = Quantity,
                                Price = SelectedEquipment.Price,
                                TotalPrice = Quantity * SelectedEquipment.Price
                            };
                            OrderItemsList.Add(NewItem);
                        }

                        UpdateOrderItemsGrid();
                        EquipmentComboBox.SelectedItem = null;
                        QuantityTextBox.Text = "1";
                    }
                }
            }
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                OrderItemPresentation Item = Btn.Tag as OrderItemPresentation;
                OrderItemsList.Remove(Item);
                UpdateOrderItemsGrid();
            }
        }

        private void UpdateOrderItemsGrid()
        {
            OrderItemsDataGrid.ItemsSource = null;
            OrderItemsDataGrid.ItemsSource = OrderItemsList;

            decimal TotalAmount = 0;
            foreach (OrderItemPresentation Item in OrderItemsList)
            {
                TotalAmount += Item.TotalPrice;
            }

            TotalAmountTextBlock.Text = TotalAmount.ToString("N2");
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedItem == null ||
                OrderDatePicker.SelectedDate == null ||
                StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Заполните обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                if (OrderItemsList.Count == 0)
                {
                    MessageBox.Show("Добавьте хотя бы один товар в заказ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    decimal TotalAmount = decimal.Parse(TotalAmountTextBlock.Text);

                    if (CurrentOrder == null)
                    {
                        Orders NewOrder = new Orders()
                        {
                            ClientId = (int)ClientComboBox.SelectedValue,
                            UserId = 1,
                            OrderDate = OrderDatePicker.SelectedDate.Value,
                            TotalAmount = TotalAmount,
                            Status = StatusComboBox.SelectedItem.ToString(),
                            DeliveryAddress = DeliveryAddressTextBox.Text.Trim(),
                            Notes = NotesTextBox.Text.Trim()
                        };

                        App.context.Orders.Add(NewOrder);
                        App.context.SaveChanges();

                        foreach (OrderItemPresentation Item in OrderItemsList)
                        {
                            OrderItems NewItem = new OrderItems()
                            {
                                OrderId = NewOrder.OrderId,
                                EquipmentId = Item.Equipment.EquipmentId,
                                Quantity = Item.Quantity,
                                Price = Item.Price
                            };
                            App.context.OrderItems.Add(NewItem);
                        }

                        App.context.SaveChanges();
                        MessageBox.Show("Заказ создан", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        CurrentOrder.ClientId = (int)ClientComboBox.SelectedValue;
                        CurrentOrder.OrderDate = OrderDatePicker.SelectedDate.Value;
                        CurrentOrder.TotalAmount = TotalAmount;
                        CurrentOrder.Status = StatusComboBox.SelectedItem.ToString();
                        CurrentOrder.DeliveryAddress = DeliveryAddressTextBox.Text.Trim();
                        CurrentOrder.Notes = NotesTextBox.Text.Trim();

                        foreach (OrderItems Item in CurrentOrder.OrderItems.ToList())
                        {
                            App.context.OrderItems.Remove(Item);
                        }

                        foreach (OrderItemPresentation Item in OrderItemsList)
                        {
                            OrderItems NewItem = new OrderItems()
                            {
                                OrderId = CurrentOrder.OrderId,
                                EquipmentId = Item.Equipment.EquipmentId,
                                Quantity = Item.Quantity,
                                Price = Item.Price
                            };
                            App.context.OrderItems.Add(NewItem);
                        }

                        App.context.SaveChanges();
                        MessageBox.Show("Заказ обновлён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    NavigationHelper.NavigateTo(new OrdersListPage());
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new OrdersListPage());
        }
    }
}