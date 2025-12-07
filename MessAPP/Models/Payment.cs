namespace MessAPP.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt {  get; set; }
        public string? TransactionRef { get; set; }
        public string? Method { get; set; }
    }
}
