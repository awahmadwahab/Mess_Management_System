namespace MessAPP.Models
{
    public class Billing
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal MealAmount { get; set; }
        public decimal WaterShare {  get; set; }
        public decimal PreviousDue { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public decimal Outstanding => MealAmount + WaterShare + PreviousDue - PaidAmount;
    }
}
