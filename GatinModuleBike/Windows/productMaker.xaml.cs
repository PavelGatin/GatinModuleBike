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
using _323gatinModuleBike.Pages;

namespace GatinModuleBike.Windows
{
    /// <summary>
    /// Логика взаимодействия для productMaker.xaml
    /// </summary>
    public partial class productMaker : Window
    {
        private _323gatinUp02moduleBikeContext db;
        private bool isEditing = false;
        public Product CurrentProduct { get; private set; }
        private string? _selectedSourceImagePath;

        public productMaker(Product? product = null)
        {
            InitializeComponent();

            if (product == null)
            {
                Title = "Добавление товара";
                DeleteButton.Visibility = Visibility.Collapsed;
                IdRead.Visibility = Visibility.Collapsed;
                isEditing = false;
                CurrentProduct = new Product();
            }
            else
            {
                Title = $"Редактирование товара";
                IdRead.Text = $"ID: {product.Id}";
                DeleteButton.Visibility = Visibility.Visible;
                IdRead.Visibility = Visibility.Visible;
                isEditing = true;
                CurrentProduct = product;
            }

            DataContext = CurrentProduct;
            db = new _323gatinUp02moduleBikeContext();
            CategoryCombo.ItemsSource = db.Categories.ToList();
            ManufacturerCombo.ItemsSource = db.Manufacturers.ToList();
            SupplierCombo.ItemsSource = db.Suppliers.ToList();
            LoadPreviewImage();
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
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(dialog.FileName);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    if (bitmap.PixelWidth > 300 || bitmap.PixelHeight > 200)
                    {
                        MessageBox.Show(
                            $"Размер изображения не должен превышать 300x200 пикселей.\nВыбранное фото: {bitmap.PixelWidth}x{bitmap.PixelHeight}",
                            "Ошибка размера",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    _selectedSourceImagePath = dialog.FileName;
                    PhotoNameText.Text = System.IO.Path.GetFileName(_selectedSourceImagePath);
                    ProductImage.Source = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось загрузить изображение: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CurrentProduct.Name))
            {
                MessageBox.Show("Укажите наименование товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(PriceBox.Text) && !double.TryParse(PriceBox.Text, out _))
            {
                MessageBox.Show("Введите корректное числовое значение цены.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(_selectedSourceImagePath))
            {
                string picturesDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Pictures");
                Directory.CreateDirectory(picturesDir);

                string fileName = System.IO.Path.GetFileName(_selectedSourceImagePath);
                string destPath = System.IO.Path.Combine(picturesDir, fileName);

                File.Copy(_selectedSourceImagePath, destPath, overwrite: true);
                CurrentProduct.PhotoLink = fileName;
            }

            CurrentProduct.Артикул = "БЕЗЫМЯННЫЙ";
            CurrentProduct.Name = NameBox.Text;
            CurrentProduct.Description = DescriptionBox.Text;
            CurrentProduct.Unit = UnitBox.Text;
            CurrentProduct.Price = Convert.ToDouble(PriceBox.Text);
            Supplier sup = (Supplier)SupplierCombo.SelectedItem;
            Category cat = (Category)CategoryCombo.SelectedItem;
            Manufacturer manu = (Manufacturer)ManufacturerCombo.SelectedItem;

            if (isEditing)
            {
                CurrentProduct.SupplierId = sup.Id;
                CurrentProduct.Supplier = sup;
                CurrentProduct.CategoryId = cat.Id;
                CurrentProduct.Category = cat;
                CurrentProduct.ManufacterId = manu.Id;
                CurrentProduct.Manufacter = manu;
            }
            else
            {
                CurrentProduct.SupplierId = sup.Id;
                CurrentProduct.CategoryId = cat.Id;
                CurrentProduct.ManufacterId = manu.Id;
            }

            DialogResult = true;
            Close();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить продукт?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                var countOrder = db.Purchases.Count(d => d.ProductId == CurrentProduct.Id);
                if(countOrder == 0)
                {
                    db.ChangeTracker.Clear();
                    db.Products.Remove(CurrentProduct);
                    db.SaveChanges();
                    DialogResult = false;
                    Close();
                }
                else
                {
                    MessageBox.Show("Товар находится в заказах", "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
