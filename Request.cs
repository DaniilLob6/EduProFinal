namespace EduProFinal.Models
{
    public class Request
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int UserId { get; set; }
        public System.DateTime Date { get; set; }
        public int RequestStatusId { get; set; }
        public int CountSeats { get; set; }
        public decimal FullPrice { get; set; }
        public string Comment { get; set; }

        public virtual Course Course { get; set; }
        public virtual User User { get; set; }
        public virtual RequestStatus RequestStatus { get; set; }
    }
}