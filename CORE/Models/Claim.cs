namespace Core.Models
{
    public class Claim
    {
        public int ClaimId { get; set; }
        public int ContractId { get; set; }
        public DateTime ClaimPeriodStart { get; set; }
        public DateTime ClaimPeriodEnd { get; set; }
        public decimal TotalAmount { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // Pending, Approved, etc.
        public string SupportingDocs { get; set; } // JSON paths
        public virtual ICollection<LectureSession> Sessions { get; set; } = new List<LectureSession>();
    }

    public class LectureSession
    {
    }
}
