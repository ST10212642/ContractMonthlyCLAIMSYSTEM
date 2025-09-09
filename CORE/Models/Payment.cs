namespace Core.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int ClaimId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string TransactionRef { get; set; }
        public decimal TaxDeducted { get; set; }
    }
}
