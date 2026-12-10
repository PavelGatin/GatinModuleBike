using GatinModuleBike.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для productMaker.xaml
    /// </summary>
    public partial class productMaker : Window
    {
        public Product CurrentProduct { get; private set; }
        private string? _selectedSourceImagePath;

        public productMaker(Product? product = null)
        {
            InitializeComponent();

            if (product == null)
            {
                Title = "Добавление товара";
                CurrentProduct = new Product();
            }
            else
            {
                Title = "Редактирование товара";
                CurrentProduct = product;
            }

            DataContext = CurrentProduct;
            LoadDictionaries();
            LoadPreviewImage();
        }

        private void LoadDictionaries()
        {
            var db = new _323gatinUp02moduleBikeContext();
            CategoryCombo.ItemsSource = db.Categories.ToList();
            ManufacturerCombo.ItemsSource = db.Manufacturers.ToList();
            SupplierCombo.ItemsSource = db.Suppliers.ToList();

            // TODO: Загрузите списки из вашей БД
            /*
            using var db = new YourDbContext();
            CategoryCombo.ItemsSource = db.Categories.ToList();
            ManufacturerCombo.ItemsSource = db.Manufacturers.ToList();
            SupplierCombo.ItemsSource = db.Suppliers.ToList();
            */
        }

        private void LoadPreviewImage()
        {
            try
            {
                string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CurrentProduct.PhotoPath.TrimStart('/'));
                if (File.Exists(fullPath))
                {
                    ProductImage.Source = new BitmapImage(new Uri(fullPath));
                    PhotoNameText.Text = string.IsNullOrWhiteSpace(CurrentProduct.PhotoLink) ? "Стандартное фото" : CurrentProduct.PhotoLink;
                }
            }
            catch
            {
            }
        }

        private void SelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };

            if (dialog.ShowDialog() == true)
            {
                _selectedSourceImagePath = dialog.FileName;
                PhotoNameText.Text = System.IO.Path.GetFileName(_selectedSourceImagePath);
                ProductImage.Source = new BitmapImage(new Uri(_selectedSourceImagePath));
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Проверка обязательного наименования вместо артикула
            if (string.IsNullOrWhiteSpace(CurrentProduct.Name))
            {
                MessageBox.Show("Укажите наименование товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка корректности цены
            if (!string.IsNullOrWhiteSpace(PriceBox.Text) && !double.TryParse(PriceBox.Text, out _))
            {
                MessageBox.Show("Введите корректное числовое значение цены.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Копирование выбранного фото в папку /Pictures/
            if (!string.IsNullOrEmpty(_selectedSourceImagePath))
            {
                string picturesDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pictures");
                Directory.CreateDirectory(picturesDir);

                string fileName = System.IO.Path.GetFileName(_selectedSourceImagePath);
                string destPath = System.IO.Path.Combine(picturesDir, fileName);

                File.Copy(_selectedSourceImagePath, destPath, overwrite: true);
                CurrentProduct.PhotoLink = fileName;
            }

            DialogResult = true;
            Close();
        }
    }
}
