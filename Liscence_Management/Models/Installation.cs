namespace Slms.Api.Models
{
    public class Installation
    {
        public int InstallationId { get; set; }

        public int DeviceId { get; set; }
        public Device? Device { get; set; }

        public int? LicenseId { get; set; }
        public License? License { get; set; }

        public string ProductName { get; set; } = string.Empty;
        public string? Version { get; set; }
        public DateTime InstallDate { get; set; }
    }
}
