using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DE2var.Models;

namespace DE2var.Pages
{
    public partial class Orders : Page
    {
        public class OrderData
        {
            public long Id { get; set; }              
            public string Code { get; set; }           
            public string Status { get; set; }
            public string Address { get; set; }
            public DateOnly DateOfOrder { get; set; }
            public DateOnly DateOfDelivery { get; set; }

            public OrderData() { }
        }

        public Orders()
        {
            InitializeComponent();

            using (var context = new BicyclesContext())
            {
                OrdersList.ItemsSource = context.Orders
                    .Select(x => new OrderData
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Status = x.Status.Name,
                        Address = x.PickupPoint.Address,
                        DateOfOrder = x.DateOfOrdering,
                        DateOfDelivery = x.DateOfDelivery
                    })
                    .ToList();
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.TitleBlock.Text = "Edit";
            mainWindow.MainFrame.Navigate(new OrderEditPage());
        }

        private void Edit(object sender, MouseButtonEventArgs e)
        {
            var data = (sender as FrameworkElement)?.DataContext as OrderData;
            if (data == null) return;                 

            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.TitleBlock.Text = "Edit";
            mainWindow.MainFrame.Navigate(new OrderEditPage(data));
        }
    }
}