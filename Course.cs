using System.Windows;
using System.Windows.Media;

namespace EduProFinal.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Direction { get; set; }
        public int Duration { get; set; }
        public System.DateTime StartDate { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public int FreeSeats { get; set; }
        public string ImagePath { get; set; }

        public Brush BackgroundColor
        {
            get
            {
                // 1. Скидка >15% от базовой стоимости
                decimal basePrice = 30000;
                if (basePrice > 0)
                {
                    decimal discount = (basePrice - Price) / basePrice * 100;
                    if (discount > 15)
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFD700"));
                }

                // 2. Осталось <10% мест
                if (Capacity > 0 && FreeSeats < Capacity * 0.1)
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB6C1"));

                return Brushes.White;
            }
        }

        public FontWeight TitleFontWeight
        {
            get
            {
                // 3. Начало через <7 дней
                var daysLeft = (StartDate - System.DateTime.Today).Days;
                return (daysLeft > 0 && daysLeft < 7) ? FontWeights.Bold : FontWeights.Normal;
            }
        }
    }
}