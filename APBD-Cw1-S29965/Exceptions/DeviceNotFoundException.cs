namespace APBD_Cw1_S29965.Exceptions;

public class DeviceNotFoundException(Guid id) : Exception($"Device {id} not found");