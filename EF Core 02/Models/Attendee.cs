using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_02.Models
{
    public class Attendee
    {
        public int AttendeeId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string PostalCode { get; set; } = null!;

        public string FullAddress => $"{Street}, {City}, {Country}, {PostalCode}";

        public Badge? Badge { get; set; }
    }
}
