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
        private _323gatinUp02moduleBikeContext db;
        private bool isAvalibleToMaker = true;
        private User currentUser;
        public orders(User user, bool isAvalibleToMaker)
        {
            InitializeComponent();
            db = new _323gatinUp02moduleBikeContext();
            currentUser = user;

            var ordersList = db.Orders
                .Include(p => p.User)
                .Include(p => p.PickupPoint)
                .Include(o => o.Status)
                .ToList();
            OrdersGrid.ItemsSource = ordersList;
            this.isAvalibleToMaker = isAvalibleToMaker;
            AddButton.IsEnabled = isAvalibleToMaker;
            EditButton.IsEnabled = isAvalibleToMaker;

            if (currentUser.RoleId == 2)
            {
                AddButton.Visibility = Visibility.Collapsed;
                EditButton.Visibility = Visibility.Collapsed;
            }
            else if(currentUser.RoleId == 3)
            {
                AddButton.Visibility = Visibility.Visible;
                EditButton.Visibility = Visibility.Visible;
            }

        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new orderMaker();
            if (window.ShowDialog() == true)
            {
                using var db = new _323gatinUp02moduleBikeContext();
                db.Orders.Add(window.CurrentOrder);
                db.SaveChanges();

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
                else
                {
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
