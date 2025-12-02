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
    public partial class AddEditEquipmentPage : Page
    {
        private Equipment CurrentEquipment;

        public AddEditEquipmentPage(Equipment EquipmentItem)
        {
            InitializeComponent();
            CurrentEquipment = EquipmentItem;
            LoadCategories();
            LoadManufacturers();
            LoadEquipmentData();
        }

        private void LoadCategories()
        {
            CategoryComboBox.SelectedValuePath = "CategoryId";
            CategoryComboBox.DisplayMemberPath = "CategoryName";
            CategoryComboBox.ItemsSource = App.context.EquipmentCategories.ToList();
        }

        private void LoadManufacturers()
        {
            ManufacturerComboBox.SelectedValuePath = "ManufacturerId";
            ManufacturerComboBox.DisplayMemberPath = "ManufacturerName";
            ManufacturerComboBox.ItemsSource = App.context.Manufacturers.ToList();
        }

        private void LoadEquipmentData()
        {
            if (CurrentEquipment != null)
            {
                TitleTextBlock.Text = "Редактирование оборудования";
                EquipmentNameTextBox.Text = CurrentEquipment.EquipmentName;
                CategoryComboBox.SelectedValue = CurrentEquipment.CategoryId;
                ManufacturerComboBox.SelectedValue = CurrentEquipment.ManufacturerId;
                ModelTextBox.Text = CurrentEquipment.Model;
                SerialNumberTextBox.Text = CurrentEquipment.SerialNumber;
                YearManufacturedTextBox.Text = CurrentEquipment.YearManufactured.ToString();
                PriceTextBox.Text = CurrentEquipment.Price.ToString();
                StockQuantityTextBox.Text = CurrentEquipment.StockQuantity.ToString();
                DescriptionTextBox.Text = CurrentEquipment.Description;
            }
            else
            {
                TitleTextBlock.Text = "Добавление оборудования";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string EquipmentName = EquipmentNameTextBox.Text.Trim();
            string Model = ModelTextBox.Text.Trim();
            string SerialNumber = SerialNumberTextBox.Text.Trim();
            string YearManufacturedText = YearManufacturedTextBox.Text.Trim();
            string PriceText = PriceTextBox.Text.Trim();
            string StockQuantityText = StockQuantityTextBox.Text.Trim();
            string Description = DescriptionTextBox.Text.Trim();

            if (string.IsNullOrEmpty(EquipmentName) ||
                CategoryComboBox.SelectedItem == null ||
                ManufacturerComboBox.SelectedItem == null ||
                string.IsNullOrEmpty(Model) ||
                string.IsNullOrEmpty(PriceText) ||
                string.IsNullOrEmpty(StockQuantityText))
            {
                MessageBox.Show("Заполните обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                decimal Price = decimal.Parse(PriceText.Replace('.', ','));
                int StockQuantity = int.Parse(StockQuantityText);
                int? YearManufactured = null;

                if (!string.IsNullOrEmpty(YearManufacturedText))
                {
                    YearManufactured = int.Parse(YearManufacturedText);
                }

                if (CurrentEquipment == null)
                {
                    Equipment NewEquipment = new Equipment()
                    {
                        EquipmentName = EquipmentName,
                        CategoryId = (int)CategoryComboBox.SelectedValue,
                        ManufacturerId = (int)ManufacturerComboBox.SelectedValue,
                        Model = Model,
                        SerialNumber = SerialNumber,
                        YearManufactured = YearManufactured,
                        Price = Price,
                        StockQuantity = StockQuantity,
                        Description = Description
                    };

                    App.context.Equipment.Add(NewEquipment);
                    App.context.SaveChanges();
                    MessageBox.Show("Оборудование добавлено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    CurrentEquipment.EquipmentName = EquipmentName;
                    CurrentEquipment.CategoryId = (int)CategoryComboBox.SelectedValue;
                    CurrentEquipment.ManufacturerId = (int)ManufacturerComboBox.SelectedValue;
                    CurrentEquipment.Model = Model;
                    CurrentEquipment.SerialNumber = SerialNumber;
                    CurrentEquipment.YearManufactured = YearManufactured;
                    CurrentEquipment.Price = Price;
                    CurrentEquipment.StockQuantity = StockQuantity;
                    CurrentEquipment.Description = Description;

                    App.context.SaveChanges();
                    MessageBox.Show("Оборудование обновлено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                NavigationHelper.NavigateTo(new EquipmentListPage());
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new EquipmentListPage());
        }
    }
}