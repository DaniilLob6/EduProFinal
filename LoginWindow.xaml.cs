using EduProFinal.Services;
using System.Windows;

namespace EduProFinal.Views
{
    public partial class LoginWindow : Window
    {
        private AuthService _authService;

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var role = _authService.TryAuth(LoginTextBox.Text, PasswordBox.Password);

            if (role != null)
            {
                var mainWindow = new MainWindow(role);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка");
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow(null);
            mainWindow.Show();
            this.Close();
        }
    }
}