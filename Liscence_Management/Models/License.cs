//using Liscence_Management.Models;

namespace Slms.Api.Models
{
    public class License
    {
        public int LicenseId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public string LicenseType { get; set; } = string.Empty; // per_user, per_device, concurrent, subscription
        public int TotalEntitlements { get; set; }
        public int Assigned { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal Cost { get; set; }
        public string Currency { get; set; } = "INR";
        public string? Notes { get; set; }

        public ICollection<Installation>? Installations { get; set; }
    }
}
