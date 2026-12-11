using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using DE2var.Models;

namespace DE2var.Pages
{
    public partial class EditPage : Page
    {
        public class ProductData
        {
            public long Id { get; set; }             
            public string Article { get; set; }
            public string Category { get; set; }
            public string Name { get; set; }
            public string description { get; set; }
            public string Producer { get; set; }
            public string Supplier { get; set; }
            public decimal cost { get; set; }
            public string Measurement { get; set; }
            public long amount { get; set; }
            public long discount { get; set; }
            public string image { get; set; }

            public ProductData() { }
        }

        private long _productId;                      
        private string _currentImageFile;             
        private bool _isEdit;

        public EditPage() : this(null) { }

        public EditPage(Catalogue.ProductData product)
        {
            InitializeComponent();

            if (product == null)
            {
                _isEdit = false;
                _productId = 0;
                _currentImageFile = null;
                ShowImage(Catalogue.GetImagePath(null));
            }
            else
            {
                _isEdit = true;
                _productId = product.Id;
                _currentImageFile = LoadExisting(product.Id);
            }

            LoadDictionaries();
        }

        private string LoadExisting(long productId)
        {
            using (var context = new BicyclesContext())
            {
                var p = context.Products
                    .Include(x => x.Category)
                    .Include(x => x.Producer)
                    .Include(x => x.Supplier)
                    .Include(x => x.Measurement)
                    .FirstOrDefault(x => x.Id == productId);

                if (p == null)
                {
                    MessageBox.Show("Товар не найден.");
                    _isEdit = false;
                    return null;
                }

                ArticleBox.Text = p.Article;
                NameBox.Text = p.Name;
                DescriptionBox.Text = p.Description;
                CostBox.Text = p.Cost.ToString(CultureInfo.InvariantCulture);
                AmountBox.Text = p.Amount.ToString();
                DiscountBox.Text = p.Discount.ToString();

                CategoryBox.SelectedItem = p.Category.Name;
                ProducerBox.SelectedItem = p.Producer.Name;
                SupplierBox.SelectedItem = p.Supplier.Name;
                MeasurementBox.SelectedItem = p.Measurement.Name;

                ShowImage(Catalogue.GetImagePath(p.Image));
                return p.Image;
            }
        }

        private void LoadDictionaries()
        {
            using (var context = new BicyclesContext())
            {
                CategoryBox.ItemsSource = context.Categories.Select(c => c.Name).ToList();
                ProducerBox.ItemsSource = context.Producers.Select(c => c.Name).ToList();
                SupplierBox.ItemsSource = context.Suppliers.Select(c => c.Name).ToList();
                MeasurementBox.ItemsSource = context.Measurements.Select(c => c.Name).ToList();
            }
        }

        private void ShowImage(string path)
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(File.Exists(path)
                ? path
                : Catalogue.GetImagePath(null));
            bmp.EndInit();
            ImageBox.Source = bmp;
        }

        private void ImageBox_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp"
            };
            if (dlg.ShowDialog() != true) return;

            _currentImageFile = Path.GetFileName(dlg.FileName);
            ShowImage(dlg.FileName);
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigateBack();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(ArticleBox.Text) ||
                CategoryBox.SelectedItem == null ||
                ProducerBox.SelectedItem == null ||
                SupplierBox.SelectedItem == null ||
                MeasurementBox.SelectedItem == null)
            {
                MessageBox.Show("Заполните обязательные поля.");
                return;
            }

            if (!decimal.TryParse(CostBox.Text, NumberStyles.Number,
                                  CultureInfo.InvariantCulture, out decimal cost) ||
                !long.TryParse(AmountBox.Text, out long amount) ||
                !long.TryParse(DiscountBox.Text, out long discount))
            {
                MessageBox.Show("Проверьте числовые поля: цена, количество, скидка.");
                return;
            }

            using (var context = new BicyclesContext())
            using (var tx = context.Database.BeginTransaction())     
            {
                try
                {
                    Product entity = _isEdit
                        ? context.Products.FirstOrDefault(x => x.Id == _productId)
                        : new Product();

                    if (entity == null)
                    {
                        MessageBox.Show("Товар не найден.");
                        return;
                    }

                    var category = context.Categories
                        .FirstOrDefault(c => c.Name == (string)CategoryBox.SelectedItem);
                    var producer = context.Producers
                        .FirstOrDefault(c => c.Name == (string)ProducerBox.SelectedItem);
                    var supplier = context.Suppliers
                        .FirstOrDefault(c => c.Name == (string)SupplierBox.SelectedItem);
                    var measurement = context.Measurements
                        .FirstOrDefault(c => c.Name == (string)MeasurementBox.SelectedItem);

                    if (category == null || producer == null ||
                        supplier == null || measurement == null)
                    {
                        MessageBox.Show("Не удалось найти выбранные справочные значения.");
                        return;
                    }

                    entity.Article = ArticleBox.Text;
                    entity.Name = NameBox.Text;
                    entity.Description = DescriptionBox.Text;
                    entity.Cost = cost;
                    entity.Amount = amount;
                    entity.Discount = discount;

                    entity.CategoryId = category.Id;
                    entity.ProducerId = producer.Id;
                    entity.SupplierId = supplier.Id;
                    entity.MeasurementId = measurement.Id;

                    if (!string.IsNullOrWhiteSpace(_currentImageFile))
                        entity.Image = _currentImageFile;

                    if (!_isEdit) context.Products.Add(entity);

                    context.SaveChanges();
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                    return;
                }
            }

            NavigateBack();
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_isEdit)
            {
                MessageBox.Show("Невозможно удалить несуществующий объект!");
                return;
            }

            using (var context = new BicyclesContext())
            {
                if (context.OrderContents.Any(oc => oc.ProductId == _productId))
                {
                    MessageBox.Show("Нельзя удалить товар, который присутствует в заказах.");
                    return;
                }

                var entity = context.Products.FirstOrDefault(x => x.Id == _productId);
                if (entity == null) return;

                context.Products.Remove(entity);
                context.SaveChanges();
            }

            NavigateBack();
        }

        private void NavigateBack()
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.TitleBlock.Text = "Catalogue";

            Models.Auth auth = null;
            if (mainWindow.session != null)
            {
                using (var ctx = new BicyclesContext())
                    auth = ctx.Auths.FirstOrDefault(x => x.Id == mainWindow.session.AuthId);
            }
            mainWindow.MainFrame.Navigate(new Catalogue(auth));
        }
    }
}