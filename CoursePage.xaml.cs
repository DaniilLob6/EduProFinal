using EduProFinal.Models;
using System.Collections.Generic;
using System.Windows.Controls;

namespace EduProFinal.Views
{
    public partial class CoursePage : Page
    {
        public CoursePage()
        {
            InitializeComponent();
            LoadTestData();
        }

        private void LoadTestData()
        {
            var courses = new List<Course>
            {
                new Course
                {
                    Id = 1,
                    Name = "Разработка на C#",
                    Direction = "Программирование",
                    Duration = 120,
                    StartDate = System.DateTime.Today.AddDays(3),
                    Price = 25000,
                    Capacity = 20,
                    FreeSeats = 1
                },
                new Course
                {
                    Id = 2,
                    Name = "Веб-дизайн",
                    Direction = "Дизайн",
                    Duration = 80,
                    StartDate = System.DateTime.Today.AddDays(30),
                    Price = 15000,
                    Capacity = 15,
                    FreeSeats = 10
                },
                new Course
                {
                    Id = 3,
                    Name = "Базы данных SQL",
                    Direction = "Администрирование",
                    Duration = 100,
                    StartDate = System.DateTime.Today.AddDays(10),
                    Price = 30000,
                    Capacity = 25,
                    FreeSeats = 12
                },
                new Course
                {
                    Id = 4,
                    Name = "Мобильная разработка",
                    Direction = "Программирование",
                    Duration = 150,
                    StartDate = System.DateTime.Today.AddDays(60),
                    Price = 35000,
                    Capacity = 18,
                    FreeSeats = 15
                }
            };

            CoursesList.ItemsSource = courses;
        }

        private void RequestsButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RequestPage());
        }
    }
}