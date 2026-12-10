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
        public Order CurrentOrder { get; private set; }

        // Если order == null — создание нового заказа, иначе — редактирование
        public orderMaker(Order? order = null)
        {
            InitializeComponent();

            if (order == null)
            {
                Title = "Создание заказа";
                CurrentOrder = new Order
                {
                    OrderDate = DateTime.Today,
                    DeliveryDate = DateTime.Today.AddDays(3),
                    // Генерируем случайный трёхзначный код получения по умолчанию
                    PickupCode = new Random().Next(100, 1000)
                };
            }
            else
            {
                Title = "Редактирование заказа";
                CurrentOrder = order;
            }

            DataContext = CurrentOrder;
            LoadDictionaries();
        }

        private void LoadDictionaries()
        {
            // TODO: Загрузите справочники из вашей БД
            /*
            using var db = new YourDbContext();
            StatusCombo.ItemsSource = db.StatusOrders.ToList();
            PickupPointCombo.ItemsSource = db.PickupPoints.ToList();
            UserCombo.ItemsSource = db.Users.ToList();
            */
            using var db = new _323gatinUp02moduleBikeContext();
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

            DialogResult = true;
            Close();
        }
    }
}
