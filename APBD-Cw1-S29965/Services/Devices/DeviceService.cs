using APBD_Cw1_S29965.Enums;
using APBD_Cw1_S29965.Exceptions;
using DeviceType = APBD_Cw1_S29965.Models.Device.Device;

namespace APBD_Cw1_S29965.Services.Devices;

public class DeviceService : IDeviceService
{
    private readonly List<DeviceType> _devices = [];

    public void Clear()
    {
        _devices.Clear();
    }

    public void AddDevice(DeviceType device)
    {
        _devices.Add(device);
    }

    public void RemoveDevice(DeviceType device)
    {
        _devices.Remove(device);
    }
    
    public List<DeviceType> GetAll()
    {
        return _devices.ToList();
    }
    
    public List<DeviceType> GetAvailable()
    {
        return _devices.Where(device => device.Status == DeviceStatus.Available).ToList();
    }

    public void SetStatus(Guid id, DeviceStatus status, DeviceUnavailabilityReason? reason = null)
    {
        if (status == DeviceStatus.Available && reason is not null)
        {
            throw new InvalidDeviceStatusException();
        }

        var device = _devices.FirstOrDefault(device => device.Id == id);

        if (device is null)
        {
            throw new DeviceNotFoundException(id);
        }
        
        device.Status = status;
        device.UnavailabilityReason = reason;
    }
}