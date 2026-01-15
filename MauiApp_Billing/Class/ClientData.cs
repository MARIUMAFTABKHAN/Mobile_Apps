using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp_Billing.Class
{
    internal class ClientData
    {
        public int Id { get; set; }

        public string? Status { get; set; }

        public string? ClientName { get; set; }

        public string? ClientAbreviation { get; set; }

        public int? MainCategory { get; set; }

        public int? SubCategory { get; set; }

        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public string? AddressLine3 { get; set; }

        public string? AddressLine4 { get; set; }

        public int? Agency { get; set; }

        public byte? EditionResponsible { get; set; }

        public string? TelephoneNos { get; set; }

        public string? FaxNos { get; set; }

        public string? EmailAddress { get; set; }

        public int? DealingExecutive { get; set; }

        public string? ClientBrand { get; set; }

        public string? ClientAgency { get; set; }

        public string? ClientMbh { get; set; }

        public string? ClientType { get; set; }

        public bool? Amr { get; set; }

        public string? RecAddedBy { get; set; }

        public DateTime? RecAddedDate { get; set; }

        public DateTime? RecAddedTime { get; set; }

        public string? RecEditedBy { get; set; }

        public DateTime? RecEditedDate { get; set; }

        public DateTime? RecEditedTime { get; set; }

        public bool CExport { get; set; }

        public byte? CreditDays { get; set; }

        public double? CreditLimit { get; set; }

        public Guid Rowguid { get; set; }
    }
}
