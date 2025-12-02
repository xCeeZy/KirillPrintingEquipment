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
    public partial class EquipmentListPage : Page
    {
        public EquipmentListPage()
        {
            InitializeComponent();
            LoadCategories();
            LoadData();
        }

        private void LoadCategories()
        {
            List<EquipmentCategories> CategoriesList = new List<EquipmentCategories>();
            EquipmentCategories AllCategories = new EquipmentCategories()
            {
                CategoryId = 0,
                CategoryName = "Все категории"
            };
            CategoriesList.Add(AllCategories);

            foreach (EquipmentCategories CategoryItem in App.context.EquipmentCategories.ToList())
            {
                CategoriesList.Add(CategoryItem);
            }

            CategoryFilterComboBox.SelectedValuePath = "CategoryId";
            CategoryFilterComboBox.DisplayMemberPath = "CategoryName";
            CategoryFilterComboBox.ItemsSource = CategoriesList;
            CategoryFilterComboBox.SelectedIndex = 0;
        }

        private void LoadData()
        {
            List<Equipment> EquipmentList = App.context.Equipment.ToList();
            EquipmentDataGrid.ItemsSource = EquipmentList;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterData();
        }

        private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterData();
        }

        private void FilterData()
        {
            string SearchText = SearchTextBox.Text.ToLower().Trim();
            int CategoryId = CategoryFilterComboBox.SelectedValue != null ? (int)CategoryFilterComboBox.SelectedValue : 0;

            List<Equipment> FilteredList = new List<Equipment>();
            foreach (Equipment EquipmentItem in App.context.Equipment.ToList())
            {
                bool MatchesSearch = EquipmentItem.EquipmentName.ToLower().Contains(SearchText) ||
                                    EquipmentItem.Model.ToLower().Contains(SearchText) ||
                                    EquipmentItem.Manufacturers.ManufacturerName.ToLower().Contains(SearchText);

                bool MatchesCategory = CategoryId == 0 || EquipmentItem.CategoryId == CategoryId;

                if (MatchesSearch && MatchesCategory)
                {
                    FilteredList.Add(EquipmentItem);
                }
            }

            EquipmentDataGrid.ItemsSource = FilteredList;
        }

        private void AddEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationHelper.NavigateTo(new AddEditEquipmentPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int EquipmentId = (int)Btn.Tag;
                Equipment EquipmentItem = App.context.Equipment.Find(EquipmentId);
                if (EquipmentItem != null)
                {
                    NavigationHelper.NavigateTo(new AddEditEquipmentPage(EquipmentItem));
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int EquipmentId = (int)Btn.Tag;
                Equipment EquipmentItem = App.context.Equipment.Find(EquipmentId);

                if (EquipmentItem != null)
                {
                    MessageBoxResult Result = MessageBox.Show(
                        "Вы уверены, что хотите удалить оборудование?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (Result == MessageBoxResult.Yes)
                    {
                        App.context.Equipment.Remove(EquipmentItem);
                        App.context.SaveChanges();
                        MessageBox.Show("Оборудование удалено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadData();
                    }
                }
            }
        }
    }
}