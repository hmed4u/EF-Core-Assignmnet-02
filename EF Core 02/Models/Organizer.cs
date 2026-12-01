using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_02.Models
{
    public class Organizer
    {
        public int OrganizerId { get; set; }
        public string Name { get; set; } = null!;
        public string? CompanyName { get; set; }
        public bool IsVerified { get; set; }

        public OrganizerProfile Profile { get; set; } = null!;
        public List<Event> Events { get; set; } = new();
    }
}
