namespace Core.Models
{
    public class AuditLog
    {
        public int LogId { get; set; }
        public int EntityId { get; set; }
        public string EntityType { get; set; }
        public string Action { get; set; }
        public int UserId { get; set; }
        public DateTime Timestamp { get; set; }
        public string OldValue { get; set; } // JSON diff
        public string NewValue { get; set; }
    }
}
