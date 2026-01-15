using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp_Contact.Class
{
    public class DetailUserData
    {
        public int id { get; set; }
        public string visitto { get; set; }
        public int agencyclientid { get; set; }
        public string? AgecnyClientname { get; set; }
        public int brandid { get; set; }
        public string brandName { get; set; }
        public DateOnly visitdate { get; set; }
        public TimeOnly? visittime { get; set; }
        public string recaddedby { get; set; }
        public string username { get; set; }
        public DateTime? recaddeddatetime { get; set; }
        public int? contactreportid { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string mode { get; set; }
    }
}
