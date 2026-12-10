using GatinModuleBike.Models;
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

namespace GatinModuleBike.Pages
{
    /// <summary>
    /// Логика взаимодействия для orders.xaml
    /// </summary>
    public partial class orders : Page
    {
        private bool isAvalibleToMaker = true;
        public orders(bool isAvalibleToMaker)
        {
            InitializeComponent();
            var db = new _323gatinUp02moduleBikeContext();

            var ordersList = db.Orders
                .Include(p => p.User)
                .Include(p => p.PickupPoint)
                .Include(o => o.Status)
                .ToList();
            OrdersGrid.ItemsSource = ordersList;
            this.isAvalibleToMaker = isAvalibleToMaker;
            AddButton.IsEnabled = isAvalibleToMaker;
            EditButton.IsEnabled = isAvalibleToMaker;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            //создаем окно с добавлением
            var window = new orderMaker();
            if (window.ShowDialog() == true)
            {
                using var db = new _323gatinUp02moduleBikeContext();
                db.Orders.Add(window.CurrentOrder);
                db.SaveChanges();

                // Здесь обновите ваш DataGrid
                var ordersList = db.Orders
                .Include(p => p.User)
                .Include(p => p.PickupPoint)
                .Include(o => o.Status)
                .ToList();
                OrdersGrid.ItemsSource = ordersList;
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if(OrdersGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите заказ для редактирования!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (OrdersGrid.SelectedItem is Order selectedOrder)
            {
                var window = new orderMaker(selectedOrder);
                if (window.ShowDialog() == true)
                {
                    using var db = new _323gatinUp02moduleBikeContext();
                    db.Orders.Update(window.CurrentOrder);
                    db.SaveChanges();
                    var ordersList = db.Orders
                    .Include(p => p.User)
                    .Include(p => p.PickupPoint)
                    .Include(o => o.Status)
                    .ToList();
                    OrdersGrid.ItemsSource = ordersList;
                }
            }
        }
    }
}
