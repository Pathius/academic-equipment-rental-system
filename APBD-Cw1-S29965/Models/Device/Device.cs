using APBD_Cw1_S29965.Enums;

namespace APBD_Cw1_S29965.Models.Device;

public abstract class Device
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; }
    public DeviceStatus Status { get; set; }
    public DeviceUnavailabilityReason? UnavailabilityReason { get; set; }
    
    protected Device(string name, DeviceStatus status, DeviceUnavailabilityReason? reason = null) {
        Name = name;
        Status = status;
        UnavailabilityReason = reason;
    }
}