using EduProFinal.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace EduProFinal.Views
{
    public partial class RequestPage : Page
    {
        private List<Request> _allRequests;
        private bool _sortAscending = false;

        public RequestPage()
        {
            InitializeComponent();
            LoadTestData();
            InitializeFilters();
        }

        private void LoadTestData()
        {
            _allRequests = new List<Request>
            {
                new Request
                {
                    Id = 1,
                    User = new User { FullName = "Иванов Иван Иванович" },
                    Course = new Course { Name = "Разработка на C#" },
                    Date = System.DateTime.Today.AddDays(-2),
                    RequestStatus = new RequestStatus { Id = 1, Name = "Новая" },
                    CountSeats = 2,
                    FullPrice = 50000
                },
                new Request
                {
                    Id = 2,
                    User = new User { FullName = "Петрова Мария Сергеевна" },
                    Course = new Course { Name = "Веб-дизайн" },
                    Date = System.DateTime.Today.AddDays(-5),
                    RequestStatus = new RequestStatus { Id = 2, Name = "Подтверждена" },
                    CountSeats = 1,
                    FullPrice = 15000
                },
                new Request
                {
                    Id = 3,
                    User = new User { FullName = "Сидоров Алексей Петрович" },
                    Course = new Course { Name = "Базы данных SQL" },
                    Date = System.DateTime.Today.AddDays(-1),
                    RequestStatus = new RequestStatus { Id = 3, Name = "Отменена" },
                    CountSeats = 3,
                    FullPrice = 90000
                }
            };

            RequestsList.ItemsSource = _allRequests;
        }

        private void InitializeFilters()
        {
            var statuses = new List<RequestStatus>
            {
                new RequestStatus { Id = 0, Name = "Все статусы" },
                new RequestStatus { Id = 1, Name = "Новая" },
                new RequestStatus { Id = 2, Name = "Подтверждена" },
                new RequestStatus { Id = 3, Name = "Отменена" }
            };

            StatusFilterComboBox.ItemsSource = statuses;
            StatusFilterComboBox.SelectedIndex = 0;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            _sortAscending = !_sortAscending;
            SortButton.Content = _sortAscending ? "По дате ▲" : "По дате ▼";
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = _allRequests.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                var search = SearchTextBox.Text.ToLower();
                filtered = filtered.Where(r =>
                    r.User.FullName.ToLower().Contains(search) ||
                    r.Id.ToString().Contains(search) ||
                    r.Course.Name.ToLower().Contains(search));
            }

            var selectedStatus = StatusFilterComboBox.SelectedItem as RequestStatus;
            if (selectedStatus != null && selectedStatus.Id != 0)
            {
                filtered = filtered.Where(r => r.RequestStatus.Id == selectedStatus.Id);
            }

            filtered = _sortAscending
                ? filtered.OrderBy(r => r.Date)
                : filtered.OrderByDescending(r => r.Date);

            RequestsList.ItemsSource = filtered.ToList();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            var requestWindow = new RequestWindow();
            requestWindow.ShowDialog();
        }

        private void ViewRequest_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                MessageBox.Show($"Просмотр заявки #{requestId}", "Просмотр");
            }
        }

        private void ChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                MessageBox.Show($"Изменение статуса заявки #{requestId}", "Изменение статуса");
            }
        }
    }
}