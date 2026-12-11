using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DE2var.Models;

namespace DE2var.Pages
{
    public partial class Auth : Page
    {
        public Auth()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Password;

            using (var context = new BicyclesContext())
            {
                Models.Auth user = context.Auths
                    .FirstOrDefault(x => x.Login == login && x.Password == password);

                if (user == null)
                {
                    PasswordBox.Password = "";
                    MessageBox.Show("Неверный логин или пароль.");   
                    return;
                }

                var mainWindow = Window.GetWindow(this) as MainWindow;

                var session = context.Users.FirstOrDefault(x => x.AuthId == user.Id);
                if (session == null)                                  
                {
                    MessageBox.Show("Для пользователя не найдена запись.");
                    return;
                }

                mainWindow.session = session;
                mainWindow.UserTextBlock.Text =
                    $"{session.Surname} {session.Name} {session.MiddleName}".Trim();

                var adminId = context.Roles
                    .Where(r => r.Name == "Администратор")
                    .Select(r => r.Id)
                    .FirstOrDefault();

                if (session.RoleId == adminId)
                    mainWindow.OrdersBtn.Visibility = Visibility.Visible;

                ToCatalogue(user);
            }
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.session = null;                           
            mainWindow.UserTextBlock.Text = "Гость";
            ToCatalogue(null);
        }

        private void ToCatalogue(Models.Auth auth)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.TitleBlock.Text = "Catalogue";
            mainWindow.ExitBtn.Visibility = Visibility.Visible;
            mainWindow.MainFrame.Navigate(new Catalogue(auth));
        }
    }
}