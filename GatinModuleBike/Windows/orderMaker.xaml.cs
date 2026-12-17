using GatinModuleBike.Models;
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
using System.Windows.Shapes;

namespace GatinModuleBike.Windows
{
    /// <summary>
    /// Логика взаимодействия для orderMaker.xaml
    /// </summary>
    public partial class orderMaker : Window
    {
        private _323gatinUp02moduleBikeContext db;
        private bool isEditing = false;
        public Order CurrentOrder { get; private set; }

        public orderMaker(Order? order = null)
        {
            InitializeComponent();

            if (order == null)
            {
                Title = "Создание заказа";
                DeleteButton.Visibility = Visibility.Collapsed;
                CurrentOrder = new Order
                {
                    OrderDate = DateTime.Today,
                    DeliveryDate = DateTime.Today.AddDays(3),
                    PickupCode = new Random().Next(100, 1000)
                };
            }
            else
            {
                Title = "Редактирование заказа";
                DeleteButton.Visibility = Visibility.Visible;
                CurrentOrder = order;
            }

            DataContext = CurrentOrder;
            db = new _323gatinUp02moduleBikeContext();
            StatusCombo.ItemsSource = db.StatusOrders.ToList();
            PickupPointCombo.ItemsSource = db.PickupPoints.ToList();
            UserCombo.ItemsSource = db.Users.ToList();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentOrder.OrderDate == null || CurrentOrder.DeliveryDate == null)
            {
                MessageBox.Show("Укажите дату заказа и дату доставки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CurrentOrder.StatusId == null)
            {
                MessageBox.Show("Выберите статус заказа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CurrentOrder.PickupPointId == null)
            {
                MessageBox.Show("Выберите пункт выдачи.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(PickupCodeBox.Text) && !double.TryParse(PickupCodeBox.Text, out _))
            {
                MessageBox.Show("Код получения должен быть числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }



            if (isEditing)
            {
                CurrentOrder.OrderDate = OrderDatePicker.SelectedDate;
                CurrentOrder.DeliveryDate = DeliveryDatePicker.SelectedDate;
                StatusOrder statOrd = (StatusOrder)StatusCombo.SelectedItem;
                CurrentOrder.StatusId = statOrd.Id;
                CurrentOrder.Status = statOrd;
                PickupPoint pickupPoint = (PickupPoint)PickupPointCombo.SelectedItem;
                CurrentOrder.PickupPointId = pickupPoint.Id;
                CurrentOrder.PickupPoint = pickupPoint;
                User user = (User)UserCombo.SelectedItem;
                CurrentOrder.UserId = user.Id;
                CurrentOrder.User = user;
                CurrentOrder.PickupCode = Convert.ToDouble(PickupCodeBox.Text);
            }
            else
            {
                CurrentOrder.OrderDate = OrderDatePicker.SelectedDate;
                CurrentOrder.DeliveryDate = DeliveryDatePicker.SelectedDate;
                StatusOrder statOrd = (StatusOrder)StatusCombo.SelectedItem;
                CurrentOrder.StatusId = statOrd.Id;
                PickupPoint pickupPoint = (PickupPoint)PickupPointCombo.SelectedItem;
                CurrentOrder.PickupPointId = pickupPoint.Id;
                User user = (User)UserCombo.SelectedItem;
                CurrentOrder.UserId = user.Id;
                CurrentOrder.PickupCode = Convert.ToDouble(PickupCodeBox.Text);
            }

            DialogResult = true;
            Close();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                db.ChangeTracker.Clear();
                db.Orders.Remove(CurrentOrder);
                db.SaveChanges();
                DialogResult = false;
                Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
