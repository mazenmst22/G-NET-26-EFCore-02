using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_EFCore_02.Model_Classes__EFCore_
{
    public class Register
    {
        public int RegisterId { get; set; }
        public int AttendeeId { get; set; }
        public string Note { get; set; }
        public DateTime RegisterDate { get; set; }
        public Event Event { get; set; }
        public Attendee Attendee { get; set; }

    }
}
