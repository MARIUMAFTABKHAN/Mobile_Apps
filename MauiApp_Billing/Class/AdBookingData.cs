using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp_Billing.Class
{
    public class AdBookingData
    {
        
        public DateTime? BookingDate { get; set; }
        public int PublicationId { get; set; }
        //public string? PublicationName { get; set; }
        public string? UserId { get; set; }
        public int? SubCategoryId { get; set; }
        public int? ClientId { get; set; }
      //  public string? ClientName { get; set; }
        public int? AgencyId { get; set; }
        //public string? AgencyName { get; set; }
        public string? Ro { get; set; }
        public byte? Cm { get; set; }
        public byte? Col { get; set; }
        public string? Caption { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }
        public DateTime? AsOnDate { get; set; }
        public string? Remarks { get; set; }
        public int? GroupCompBaseStation { get; set; }
        public bool? DummyGeneration { get; set; }
        public string? RecAddedBy { get; set; }
        public DateTime? RecAddedDateTime { get; set; }
        public string? RecEditedBy { get; set; }
        public string? WindowsId { get; set; }
        public string? SystemName { get; set; }
        public Guid Rowguid { get; set; }
        public DateTime? GenerationDateTime { get; set; }
        public int? DummyGenerationDetailId { get; set; }
        public bool? IsWebBooking { get; set; }
        public bool? IsConfirm { get; set; }
        public bool? IsCancelled { get; set; }


    }
}
