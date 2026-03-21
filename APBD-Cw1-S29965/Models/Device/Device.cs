using APBD_Cw1_S29965.Enums;

namespace APBD_Cw1_S29965.Models.Device;

public abstract class Device
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; }
    public DeviceStatus Status { get; set; }
    
    protected Device(string name, DeviceStatus status) {
        Name = name;
        Status = status;
    }
}