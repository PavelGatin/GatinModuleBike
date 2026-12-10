using GatinModuleBike.Models;
using GatinModuleBike.Pages;
using Microsoft.EntityFrameworkCore;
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

namespace _323gatinModuleBike.Pages
{
    /// <summary>
    /// Логика взаимодействия для main.xaml
    /// </summary>
    public partial class main : Page
    {
        User? currentUser;
        private List<Product> _allProducts = new List<Product>();
        public main(User? user)
        {
            InitializeComponent();
            currentUser = user;

            if (user != null)
            {
                Username.Content = user.Name;
                UserButton.Content = "Выйти";
                if (user.RoleId == 1)
                {
                    MainGrid.ColumnDefinitions[0].Width = new GridLength(0);
                }
            }
            else
            {
                Username.Content = "Гость";
                UserButton.Content = "Войти";
                MainGrid.ColumnDefinitions[0].Width = new GridLength(0);
            }

            var db = new _323gatinUp02moduleBikeContext();

            _allProducts = db.Products
                    .Include(p => p.Category)
                    .Include(p => p.Manufacter)
                    .Include(p => p.Supplier)
                    .Include(p => p.Storages)
                    .Include(p => p.Discounts)
                    .ToList();

            ProductsGrid.ItemsSource = _allProducts;

            var categories = db.Categories.ToList();
            categories.Insert(0, new Category { Id = 0, Name = "Все категории" });
            CategoryBox.ItemsSource = categories;
            CategoryBox.SelectedIndex = 0;

            var manufacters = db.Manufacturers.ToList();
            manufacters.Insert(0, new Manufacturer { Id = 0, Name = "Все производители" });
            ManufacterBox.ItemsSource = manufacters;
            ManufacterBox.SelectedIndex = 0;

            var suppliers = db.Suppliers.ToList();
            suppliers.Insert(0, new Supplier { Id = 0, Name = "Все поставщики" });
            SupplierBox.ItemsSource = suppliers;
            SupplierBox.SelectedIndex = 0;
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var db = new _323gatinUp02moduleBikeContext();
            IEnumerable<Product> filtered = _allProducts;

            if (CategoryBox.SelectedItem is Category selectedCategory && selectedCategory.Id != 0)
            {
                filtered = filtered.Where(p => p.CategoryId == selectedCategory.Id);
            }

            if (ManufacterBox.SelectedItem is Manufacturer selectedManufacter && selectedManufacter.Id != 0)
            {
                filtered = filtered.Where(p => p.ManufacterId == selectedManufacter.Id);
            }

            if (SupplierBox.SelectedItem is Supplier selectedSupplier && selectedSupplier.Id != 0)
            {
                filtered = filtered.Where(p => p.SupplierId == selectedSupplier.Id);
            }

            string searchText = SearchingBox.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(searchText)) ||
                    (p.Артикул != null && p.Артикул.ToLower().Contains(searchText)) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchText)));
            }

            switch (SortBox.SelectedIndex)
            {
                case 1: filtered = filtered.OrderBy(p => p.Price ?? 0);
                    break;
                case 2: filtered = filtered.OrderByDescending(p => p.Price ?? 0);
                    break;
                case 3: filtered = filtered.OrderBy(p => p.TotalStock);
                    break;
                case 4: filtered = filtered.OrderByDescending(p => p.TotalStock);
                    break;
            }

            ProductsGrid.ItemsSource = filtered.ToList();
        }

        private void UserButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new auth());
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new orders(true));
        }
    }
}
