namespace SageX3OutlookApplication.DTOs

{
    public class OpportunityDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Account { get; set; }
        public decimal Value { get; set; }
        public string? Stage { get; set; }
        public Guid OwnerId { get; set; }
        // FIX: Added missing properties for the UI
        public string Title { get; set; } = string.Empty;
        public int Probability { get; set; } // Represented as 0-100

        public string Status { get; set; } = "Open";
        public DateTime ExpectedCloseDate { get; set; }
        public string SageId { get; set; } = string.Empty;
    }
}