using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DE2var.Models;

namespace DE2var.Pages
{
    public partial class Catalogue : Page
    {
        public static string GetImagePath(string image)
        {
            if (string.IsNullOrWhiteSpace(image))
                image = "picture.png";

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", image);
        }

        public class ProductData
        {
            public long Id { get; set; }            
            public string CategoryName { get; set; }
            public string description { get; set; }
            public string producer { get; set; }
            public string supplier { get; set; }
            public decimal cost { get; set; }
            public string measurement { get; set; }
            public long amount { get; set; }
            public string discount { get; set; }
            public string image { get; set; }

            public ProductData(
                long id,
                string v1,
                string description,
                string Producer,
                string Supplier,
                decimal cost,
                string measurement,
                long amount,
                long discount,
                string v2)
            {
                this.Id = id;
                this.CategoryName = v1;
                this.description = description;
                this.producer = Producer;
                this.supplier = Supplier;
                this.cost = cost;
                this.measurement = measurement;
                this.amount = amount;
                this.discount = discount.ToString() + '%';
                this.image = v2;
            }
        }

        public Catalogue(Models.Auth auth)
        {
            InitializeComponent();
            LoadData();

            using (var context = new BicyclesContext())
            {
                var user = auth != null
                    ? context.Users.FirstOrDefault(x => x.AuthId == auth.Id)
                    : null;

                var clientId = context.Roles
                    .Where(r => r.Name == "Клиент")
                    .Select(r => r.Id)
                    .FirstOrDefault();

                if (user != null && user.RoleId != clientId)
                    AddBtn.Visibility = Visibility.Visible;
            }
        }

        public void LoadData()
        {
            using (var context = new BicyclesContext())
            {
                ProductsList.ItemsSource = context.Products
                    .Select(x => new ProductData(
                        x.Id,                                                  
                        x.Category.Name + " | " + x.Name,
                        x.Description,
                        x.Producer.Name,
                        x.Supplier.Name,
                        x.Cost,
                        x.Measurement.Name,
                        x.Amount,
                        x.Discount,
                        GetImagePath(x.Image)))
                    .ToList();
            }
        }

        private void Edit(object sender, MouseButtonEventArgs e)
        {
            var data = (sender as FrameworkElement)?.DataContext as ProductData;
            if (data == null) return;                                

            var mainWindow = Window.GetWindow(this) as MainWindow;
            if (mainWindow?.session == null) return;

            using (var context = new BicyclesContext())
            {
                var clientId = context.Roles
                    .Where(r => r.Name == "Клиент")
                    .Select(r => r.Id)
                    .FirstOrDefault();

                if (mainWindow.session.RoleId == clientId) return;
            }

            mainWindow.TitleBlock.Text = "Edit";
            mainWindow.MainFrame.Navigate(new EditPage(data));
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.TitleBlock.Text = "Edit";
            mainWindow.MainFrame.Navigate(new EditPage());
        }
    }
}