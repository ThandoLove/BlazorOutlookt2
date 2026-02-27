using System;

namespace SageX3OutlookApplication.DTOs;

public class ContactDto
{
    public Guid Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Company { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // New Fields for your plan
    public string ServerName { get; set; } = "Production-01";
    public DateTime? LastActivityDate { get; set; }
    public string Status { get; set; } = "Active";

    // FIX: Added SageId to map to BPCORD/External IDs in Sage X3
    public string SageId { get; set; } = string.Empty;

    // Hidden Metadata
    public string CreatedBy { get; set; } = "Outlook_Addin_v2026";
    public string FullName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
}
