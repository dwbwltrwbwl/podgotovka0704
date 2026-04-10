using podgotovka0704.ApplicationData;
using podgotovka0704.Helpers;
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

namespace podgotovka0704.Pages
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Page
    {
        private MessageHelpers _mh = new MessageHelpers();
        public Authorization()
        {
            InitializeComponent();
        }

        private void ButtonLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TBLogin.Text;
            string password = PBPassword.Password;

            var user = AppConnect.model01.users.Where(u => u.login == login && u.password == password).FirstOrDefault();
            if (user == null)
            {
                _mh.ShowError("Неправильный логин или пароль");
                return;
            }
            else
            {
                AppConnect.CurrentUser = user;
                NavigationService.Navigate(new Pages.DataOutput());
            }
        }

        private void LabelGuest_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }
    }
}
