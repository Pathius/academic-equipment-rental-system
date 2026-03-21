using APBD_Cw1_S29965.Enums;

namespace APBD_Cw1_S29965.DTO;

public class DeviceDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public DeviceStatus Status { get; set; }
    public DeviceUnavailabilityReason? UnavailabilityReason { get; set; }

    // Laptop
    public LaptopBrand? Brand { get; set; }
    public LaptopOperatingSystem? OperatingSystem { get; set; }

    // Camera
    public double? Megapixels { get; set; }
    public bool? HasStabilization { get; set; }

    // Projector
    public int? Lumens { get; set; }
    public bool? IsMountable { get; set; }
}
