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
    public partial class CategoriesPage : Page
    {
        private EquipmentCategories CurrentCategory;

        public CategoriesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            List<EquipmentCategories> CategoriesList = App.context.EquipmentCategories.ToList();
            CategoriesDataGrid.ItemsSource = CategoriesList;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string CategoryName = CategoryNameTextBox.Text.Trim();
            string Description = DescriptionTextBox.Text.Trim();

            if (string.IsNullOrEmpty(CategoryName))
            {
                MessageBox.Show("Заполните название категории", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                if (CurrentCategory == null)
                {
                    EquipmentCategories NewCategory = new EquipmentCategories()
                    {
                        CategoryName = CategoryName,
                        Description = Description
                    };

                    App.context.EquipmentCategories.Add(NewCategory);
                    App.context.SaveChanges();
                    MessageBox.Show("Категория добавлена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    CurrentCategory.CategoryName = CategoryName;
                    CurrentCategory.Description = Description;

                    App.context.SaveChanges();
                    MessageBox.Show("Категория обновлена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                ClearForm();
                LoadData();
            }
        }

        private void CategoriesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CategoriesDataGrid.SelectedItem != null)
            {
                CurrentCategory = CategoriesDataGrid.SelectedItem as EquipmentCategories;

                if (CurrentCategory != null)
                {
                    FormTitleTextBlock.Text = "Редактировать категорию";
                    CategoryNameTextBox.Text = CurrentCategory.CategoryName;
                    DescriptionTextBox.Text = CurrentCategory.Description;
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button Btn = sender as Button;
            if (Btn != null)
            {
                int CategoryId = (int)Btn.Tag;
                EquipmentCategories Category = App.context.EquipmentCategories.Find(CategoryId);

                if (Category != null)
                {
                    MessageBoxResult Result = MessageBox.Show(
                        "Вы уверены, что хотите удалить категорию?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (Result == MessageBoxResult.Yes)
                    {
                        App.context.EquipmentCategories.Remove(Category);
                        App.context.SaveChanges();
                        MessageBox.Show("Категория удалена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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
            CurrentCategory = null;
            FormTitleTextBlock.Text = "Добавить категорию";
            CategoryNameTextBox.Text = "";
            DescriptionTextBox.Text = "";
            CategoriesDataGrid.SelectedItem = null;
        }
    }
}