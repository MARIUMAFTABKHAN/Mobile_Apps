using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp_Billing.Class
{
    public class AdVerification
    {
        public int RecId { get; set; }
        public string Publication { get; set; }
        public string Client { get; set; }
        public string Agency { get; set; }
        public bool? IsConfirmed { get; set; }
        public DateTime? BookingDate { get; set; }
    }
}
