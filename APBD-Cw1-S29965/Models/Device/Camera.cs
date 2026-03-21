using APBD_Cw1_S29965.Enums;

namespace APBD_Cw1_S29965.Models.Device;

public class Camera : Device
{
    public double Megapixels { get; set; }
    public bool HasStabilization { get; set; }
    
    public Camera(string name, DeviceStatus status, bool hasStabilization, double megapixels) : base(name, status)
    {
        Megapixels = megapixels;
        HasStabilization = hasStabilization;
    }
}