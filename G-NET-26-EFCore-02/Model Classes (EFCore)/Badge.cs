using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_EFCore_02.Model_Classes__EFCore_
{
    public class Badge
    {
        public int Id { get; set; }
        public string BadgeNumber { get; set; }
        public DateTime DateIssued { get; set; }
        public string Tier { get; set; }
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }
}
