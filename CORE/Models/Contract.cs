namespace Core.Models
{
    public class Contract
    {
        public int ContractId { get; set; }
        public string ContractorName { get; set; } // e.g., IC Lecturer name
        public string ClientName { get; set; } // e.g., Department
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalValue { get; set; } // Annual cap
        public decimal HourlyRate { get; set; }
        public string Status { get; set; } // Enum-like: Active, Expired
    }
}
