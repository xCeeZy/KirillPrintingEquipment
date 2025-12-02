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
    public partial class ManufacturersPage : Page
    {
        private Manufacturers CurrentManufacturer;

        public ManufacturersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            List<Manufacturers> ManufacturersList = App.context.Manufacturers.ToList();
            ManufacturersDataGrid.ItemsSource = ManufacturersList;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string ManufacturerName = ManufacturerNameTextBox.Text.Trim();
            string Country = CountryTextBox.Text.Trim();
            string ContactInfo = ContactInfoTextBox.Text.Trim();

            if (string.IsNullOrEmpty(ManufacturerName) || string.IsNullOrEmpty(Country))
            {
                MessageBox.Show("Заполните обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                if (CurrentManufacturer == null)
                {
                    Manufacturers NewManufacturer = new Manufacturers()
                    {
                        ManufacturerName = ManufacturerName,
                        Country = Country,
                        ContactInfo = ContactInfo
                    };

                    App.context.Manufacturers.Add(NewManufacturer);
                    App.context.SaveChanges();
                    MessageBox.Show("Производитель добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    CurrentManufacturer.ManufacturerName = ManufacturerName;
                    CurrentManufacturer.Country = Country;
                    CurrentManufacturer.ContactInfo = ContactInfo;

                    App.context.SaveChanges();
                    MessageBox.Show("Производитель обновлён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                ClearForm();
                LoadData();
            }
        }

        private void ManufacturersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ManufacturersDataGrid.SelectedItem != null)
            {
                CurrentManufacturer = ManufacturersDataGrid.SelectedItem as Manufacturers;

                if (CurrentManufacturer != null)
                {
                    FormTitleTextBlock.Text = "Редактировать производителя";
                    ManufacturerNameTextBox.Text = CurrentManufacturer.ManufacturerName;
                    CountryTextBox.Text = CurrentManufacturer.Country;
                    ContactInfoTextBox.Text = CurrentManufacturer.ContactInfo;
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int ManufacturerId = (int)Btn.Tag;
                Manufacturers Manufacturer = App.context.Manufacturers.Find(ManufacturerId);

                if (Manufacturer != null)
                {
                    MessageBoxResult Result = MessageBox.Show(
                        "Вы уверены, что хотите удалить производителя?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (Result == MessageBoxResult.Yes)
                    {
                        App.context.Manufacturers.Remove(Manufacturer);
                        App.context.SaveChanges();
                        MessageBox.Show("Производитель удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        ClearForm();
                        LoadData();
                    }
                }
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            CurrentManufacturer = null;
            FormTitleTextBlock.Text = "Добавить производителя";
            ManufacturerNameTextBox.Text = "";
            CountryTextBox.Text = "";
            ContactInfoTextBox.Text = "";
            ManufacturersDataGrid.SelectedItem = null;
        }
    }
}