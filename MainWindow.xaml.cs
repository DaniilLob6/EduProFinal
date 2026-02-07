using EduProFinal.Models;
using EduProFinal.Views;
using System.Windows;

namespace EduProFinal
{
    public partial class MainWindow : Window
    {
        private Role _userRole;

        public MainWindow(Role role)
        {
            InitializeComponent();
            _userRole = role;
            MainFrame.Navigate(new CoursePage());
        }
    }
}