namespace Core.Models
{


    public class LectureSession1
    {
        public int SessionId { get; set; }
        public int ClaimId { get; set; }
        public string Topic { get; set; }
        public DateTime SessionDate { get; set; }
        public decimal DurationHours { get; set; }
        public int AttendeeCount { get; set; }
        public bool Delivered { get; set; }
        public string Notes { get; set; }
    }
}
