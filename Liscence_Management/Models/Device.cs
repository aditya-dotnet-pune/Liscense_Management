namespace Slms.Api.Models
{
    public class Device
    {
        public int DeviceId { get; set; }
        public string Hostname { get; set; } = string.Empty;
        public string? OwnerUserId { get; set; }
        public DateTime? LastSeen { get; set; }

        public ICollection<Installation>? Installations { get; set; }
    }
}
