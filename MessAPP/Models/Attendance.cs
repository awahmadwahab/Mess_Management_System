namespace MessAPP.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public string? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public DateTime Date { get; set; }
        public string? MealType { get; set; }
        public bool Present     { get; set; }
        public string? MarkedbyUserId    { get; set; }
        public DateTime MarkedAt    { get; set; }
    }
}
