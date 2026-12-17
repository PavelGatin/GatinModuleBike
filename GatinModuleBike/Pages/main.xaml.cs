using GatinModuleBike.Models;
using GatinModuleBike.Pages;
using GatinModuleBike.Windows;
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
        private _323gatinUp02moduleBikeContext db;
        User? currentUser;
        private List<Product> _allProducts = new List<Product>();
        public main(User? user)
        {
            InitializeComponent();
            db = new _323gatinUp02moduleBikeContext();
            currentUser = user;

            OrdersButton.Visibility = Visibility.Collapsed;
            AddProductButton.Visibility = Visibility.Collapsed;

            if (user != null)
            {
                Username.Content = user.Name;
                UserButton.Content = "Выйти";
                if (user.RoleId == 1)
                {
                    MainGrid.ColumnDefinitions[0].Width = new GridLength(0);
                }else if(user.RoleId == 2)
                {
                    OrdersButton.Visibility = Visibility.Visible;
                }else if(user.RoleId == 3)
                {
                    OrdersButton.Visibility = Visibility.Visible;
                    AddProductButton.Visibility = Visibility.Visible;
                }
            }
            else
            {
                Username.Content = "Гость";
                UserButton.Content = "Войти";
                MainGrid.ColumnDefinitions[0].Width = new GridLength(0);
            }

            _allProducts = db.Products
                    .Include(p => p.Category)
                    .Include(p => p.Manufacter)
                    .Include(p => p.Supplier)
                    .Include(p => p.Storages)
                    .Include(p => p.Discounts)
                    .ToList();

            ProductsGrid.ItemsSource = _allProducts;
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            IEnumerable<Product> filtered = _allProducts;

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
            NavigationService?.Navigate(new orders(currentUser, true));
        }

        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //addProductWindow.ShowDialog();
            if(currentUser == null)
            {
                return;
            }

            if (currentUser.RoleId != 3)
            {
                MessageBox.Show("Недостаточно прав", "Редакция Товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var addProductWindow = new productMaker((Product)ProductsGrid.SelectedItem);
            if (addProductWindow.ShowDialog() == true)
            {
                using var db = new _323gatinUp02moduleBikeContext();
                db.Products.Update(addProductWindow.CurrentProduct);
                db.SaveChanges();
                var productsList = db.Products
                .Include(p => p.Supplier)
                .Include(p => p.Manufacter)
                .Include(p => p.Category)
                .Include(p => p.Storages)
                .Include(p => p.Discounts)
                .ToList();
                ProductsGrid.ItemsSource = productsList;
            }
            else
            {
                var productsList = db.Products
                .Include(p => p.Supplier)
                .Include(p => p.Manufacter)
                .Include(p => p.Category)
                .Include(p => p.Storages)
                .Include(p => p.Discounts)
                .ToList();
                ProductsGrid.ItemsSource = productsList;
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            var addProductWindow = new productMaker();
            if (addProductWindow.ShowDialog() == true)
            {
                using var db = new _323gatinUp02moduleBikeContext();
                db.Products.Add(addProductWindow.CurrentProduct);
                db.SaveChanges();
                var productsList = db.Products
                .Include(p => p.Supplier)
                .Include(p => p.Manufacter)
                .Include(p => p.Category)
                .Include(p => p.Storages)
                .Include(p => p.Discounts)
                .ToList();
                ProductsGrid.ItemsSource = productsList;
            }
        }

        private void AcceptSort()
        {
            var db = new _323gatinUp02moduleBikeContext();
            IEnumerable<Product> filtered = _allProducts;

            if (DiscountBox == null || SortBox == null || SearchingBox == null || _allProducts == null)
                return;

            string searchText = SearchingBox.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(searchText)) ||
                    (p.Артикул != null && p.Артикул.ToLower().Contains(searchText)) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchText)) ||
                    (p.Category != null && p.Category.Name.ToLower().Contains(searchText)) ||
                    (p.Manufacter != null && p.Manufacter.Name.ToLower().Contains(searchText)) ||
                    (p.Supplier != null && p.Supplier.Name.ToLower().Contains(searchText)));
            }

            switch (DiscountBox.SelectedIndex)
            {
                case 1:
                    filtered = filtered.Where(p => !p.Discounts.Any() || p.Discounts.Any(d => (d.Discount1 ?? 0) == 0));
                    break;
                case 2:
                    filtered = filtered.Where(p => p.Discounts.Any(d => d.Discount1 >= 0 && d.Discount1 <= 11));
                    break;
                case 3:
                    filtered = filtered.Where(p => p.Discounts.Any(d => d.Discount1 >= 12 && d.Discount1 <= 18));
                    break;
                case 4:
                    filtered = filtered.Where(p => p.Discounts.Any(d => d.Discount1 >= 19));
                    break;
            }

            switch (SortBox.SelectedIndex)
            {
                case 1:
                    filtered = filtered.OrderBy(p => p.Price ?? 0);
                    break;
                case 2:
                    filtered = filtered.OrderByDescending(p => p.Price ?? 0);
                    break;
                case 3:
                    filtered = filtered.OrderBy(p => p.TotalStock);
                    break;
                case 4:
                    filtered = filtered.OrderByDescending(p => p.TotalStock);
                    break;
                case 5:
                    filtered = filtered.OrderBy(p => p.Discounts.FirstOrDefault()?.Discount1 ?? 0);
                    break;
                case 6:
                    filtered = filtered.OrderByDescending(p => p.Discounts.FirstOrDefault()?.Discount1 ?? 0);
                    break;
            }

            ProductsGrid.ItemsSource = filtered.ToList();
        }

        private void DiscountBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AcceptSort();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AcceptSort();
        }

        private void SearchingBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            AcceptSort();
        }
    }
}
