namespace APBD_Cw1_S29965.DTO;

public class AppDataDto
{
    public List<DeviceDto> Devices { get; set; } = [];
    public List<UserDto> Users { get; set; } = [];
    public List<RentalRecordDto> Rentals { get; set; } = [];
}
