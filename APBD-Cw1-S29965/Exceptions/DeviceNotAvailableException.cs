namespace APBD_Cw1_S29965.Exceptions;

public class DeviceNotAvailableException(Guid id) : Exception($"Device {id} is not available for rental");
