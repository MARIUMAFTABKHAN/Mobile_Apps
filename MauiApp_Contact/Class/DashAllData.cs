using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp_Contact.Class
{
    internal class DashAllData
    {
        public int id { get; set; }
        public char visit_to { get; set; }
        public int agency_client_id { get; set; }
        public string? agency_client_name { get; set; }
        public int brand_id { get; set; }
        public string brand_name { get; set; }
        public DateOnly visit_date { get; set; }
        public TimeOnly? visit_time { get; set; }
        public string Rec_Added_by { get; set; }
        public string User_Name { get; set; }
        public DateTime Rec_Added_Datetime { get; set; }
        public int? contactreport { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }
    }
}
