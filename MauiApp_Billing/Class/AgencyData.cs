using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp_Billing.Class
{
    internal class AgencyData
    {
        public int Id { get; set; }

        public string? Status { get; set; }

        public string? AgencyName { get; set; }

        public string? AgencyType { get; set; }

        public string? Address1 { get; set; }

        public string? Address2 { get; set; }

        public string? Address3 { get; set; }

        public string? Address4 { get; set; }

        public byte? EditionResponsible { get; set; }

        public string? TelephoneNos { get; set; }

        public string? FaxNos { get; set; }

        public string? EmailAddress { get; set; }

        public byte? CreditDays { get; set; }

        public double? CreditLimit { get; set; }

        public int? DealingExecutive { get; set; }

        public bool? Amr { get; set; }

        public string? RecAddedBy { get; set; }

        public DateTime? RecAddedDate { get; set; }

        public DateTime? RecAddedTime { get; set; }

        public string? RecEditedBy { get; set; }

        public DateTime? RecEditedDate { get; set; }

        public DateTime? RecEditedTime { get; set; }

        public byte? Grp { get; set; }

        public bool CExport { get; set; }

        public Guid Rowguid { get; set; }
    }
}
