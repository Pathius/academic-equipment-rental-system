using APBD_Cw1_S29965.Enums;

namespace APBD_Cw1_S29965.Models.Device;

public class Projector : Device
{
    public bool IsMountable { get; set; }
    public int Lumens { get; set; }
    
    public Projector(string name, DeviceStatus status, bool isMountable, int lumens) : base(name, status)
    {
        Lumens = lumens;
        IsMountable = isMountable;
    }
}