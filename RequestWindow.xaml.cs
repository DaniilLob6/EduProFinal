using EduProFinal.Models;
using System.Collections.Generic;
using System.Windows;

namespace EduProFinal.Views
{
    public partial class RequestWindow : Window
    {
        private Request _request;
        private bool _isEditMode = false;

        public RequestWindow(Request request = null)
        {
            InitializeComponent();
            _request = request ?? new Request();
            _isEditMode = request != null;

            InitializeWindow();
        }

        private void InitializeWindow()
        {
            if (_isEditMode)
            {
                TitleText.Text = $"Заявка #{_request.Id}";
                DeleteButton.Visibility = Visibility.Visible;
            }

            ClientComboBox.ItemsSource = new List<User>
            {
                new User { Id = 1, FullName = "Иванов Иван Иванович" },
                new User { Id = 2, FullName = "Петрова Мария Сергеевна" },
                new User { Id = 3, FullName = "Сидоров Алексей Петрович" }
            };

            CourseComboBox.ItemsSource = new List<Course>
            {
                new Course { Id = 1, Name = "Разработка на C#", FreeSeats = 1 },
                new Course { Id = 2, Name = "Веб-дизайн", FreeSeats = 10 },
                new Course { Id = 3, Name = "Базы данных SQL", FreeSeats = 12 }
            };

            StatusComboBox.ItemsSource = new List<RequestStatus>
            {
                new RequestStatus { Id = 1, Name = "Новая" },
                new RequestStatus { Id = 2, Name = "Подтверждена" },
                new RequestStatus { Id = 3, Name = "Отменена" }
            };

            if (ClientComboBox.Items.Count > 0)
                ClientComboBox.SelectedIndex = 0;
            if (CourseComboBox.Items.Count > 0)
                CourseComboBox.SelectedIndex = 0;
            if (StatusComboBox.Items.Count > 0)
                StatusComboBox.SelectedIndex = 0;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента!", "Ошибка");
                return;
            }

            if (CourseComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите курс!", "Ошибка");
                return;
            }

            if (!int.TryParse(SeatsTextBox.Text, out int seats) || seats <= 0)
            {
                MessageBox.Show("Введите корректное количество мест!", "Ошибка");
                return;
            }

            var selectedCourse = CourseComboBox.SelectedItem as Course;
            var selectedStatus = StatusComboBox.SelectedItem as RequestStatus;

            if (selectedStatus.Name == "Подтверждена" && seats > selectedCourse.FreeSeats)
            {
                MessageBox.Show($"Недостаточно свободных мест!\nДоступно: {selectedCourse.FreeSeats}\nТребуется: {seats}",
                    "Ошибка");
                return;
            }

            MessageBox.Show("Заявка успешно сохранена!", "Успех");
            DialogResult = true;
            Close();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Удалить заявку?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MessageBox.Show("Заявка удалена!", "Успех");
                DialogResult = true;
                Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}