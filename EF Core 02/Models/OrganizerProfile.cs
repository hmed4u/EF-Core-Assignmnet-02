using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_02.Models
{
    public class OrganizerProfile
    {
        public int ProfileId { get; set; }
        public string? Biography { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? LogoUrl { get; set; }

        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; } = null!;
    }
}
