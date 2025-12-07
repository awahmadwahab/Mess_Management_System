namespace MessAPP.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public string? Department { get; set; }
        public string? RoomNo { get; set; }
        public DateTime DateTime { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
