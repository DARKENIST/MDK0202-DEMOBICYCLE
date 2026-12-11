using DE2var.Models;
using DE2var.Pages;
using System.Windows;
using System.Windows.Controls;

namespace DE2var
{
    public partial class MainWindow : Window
    {
        public User session = null;

        public MainWindow()
        {
            InitializeComponent();
            TitleBlock.Text = "Authorization";
            MainFrame.Navigate(new Pages.Auth());
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            session = null;                      
            UserTextBlock.Text = "";
            OrdersBtn.Visibility = Visibility.Hidden;   
            TitleBlock.Text = "Authorization";
            ExitBtn.Visibility = Visibility.Hidden;
            MainFrame.Navigate(new Pages.Auth());
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            if (session == null) return;

            using (var context = new BicyclesContext())
            {
                var adminId = context.Roles
                    .Where(r => r.Name == "Администратор")
                    .Select(r => r.Id)
                    .FirstOrDefault();

                if (session.RoleId != adminId) return;
            }

            TitleBlock.Text = "Orders";
            MainFrame.Navigate(new Orders());
        }
    }
}