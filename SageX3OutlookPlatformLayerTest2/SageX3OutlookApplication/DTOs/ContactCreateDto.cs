using System;
using System.Collections.Generic;
using System.Text;

namespace SageX3OutlookApplication.DTOs
{
    public class ContactCreateDto
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string CompanyName { get; set; } = "";
        public string? JobTitle { get; set; }
        public string Source { get; set; } = "Email";
        public string? Notes { get; set; }

        // HIDDEN METADATA (Not displayed in form)
        public string CreatedBy { get; set; } = "OutlookAddIn";
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }

}
