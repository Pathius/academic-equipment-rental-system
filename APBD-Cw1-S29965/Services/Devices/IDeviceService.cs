using APBD_Cw1_S29965.Enums;
using DeviceType = APBD_Cw1_S29965.Models.Device.Device;

namespace APBD_Cw1_S29965.Services.Devices;

public interface IDeviceService
{
    void Clear();
    void AddDevice(DeviceType device);
    void RemoveDevice(DeviceType device);
    List<DeviceType> GetAll();
    List<DeviceType> GetAvailable();
    void SetStatus(Guid id, DeviceStatus status, DeviceUnavailabilityReason? reason = null);
}
