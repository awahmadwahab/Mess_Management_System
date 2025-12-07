namespace MessAPP.Models
{
    public class Menu
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string? MealType { get; set; }
        public decimal Rate { get; set; }
        public string? Item { get; set; }
    }
}
