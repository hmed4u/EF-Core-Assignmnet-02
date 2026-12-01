using EF_Core_02.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_02.Models
{
    public class Badge
    {
        public int BadgeId { get; set; }
        public string BadgeNumber { get; set; } = null!;
        public DateTime IssuedDate { get; set; }
        public BadgeTier Tier { get; set; }

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }
}
