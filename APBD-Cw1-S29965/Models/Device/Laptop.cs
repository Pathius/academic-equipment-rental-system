using APBD_Cw1_S29965.Enums;

namespace APBD_Cw1_S29965.Models.Device;

public class Laptop : Device
{
    public LaptopBrand Brand { get; set; }
    public LaptopOperatingSystem OperatingSystem { get; set; }
    
    public Laptop(string name, DeviceStatus status, LaptopBrand brand, LaptopOperatingSystem operatingSystem) : base(name, status)
    {
        Brand = brand;
        OperatingSystem = operatingSystem;
    }
}
