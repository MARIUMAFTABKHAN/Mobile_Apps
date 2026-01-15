using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp_Billing.Class
{
    internal class BookingResponse
    {
        public bool Success { get; set; }
        public int RecId { get; set; }
        public DateTime InsertionDate { get; set; }
        public string Message { get; set; }
    }
}
