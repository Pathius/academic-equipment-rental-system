using UserType = APBD_Cw1_S29965.Models.User.User;
using DeviceType = APBD_Cw1_S29965.Models.Device.Device;

namespace APBD_Cw1_S29965.Models.Rental;

public class RentalRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public UserType Renter { get; set; }
    public DeviceType RentedDevice { get; set; }
    public DateTime Date { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }


    public RentalRecord(UserType renter, DeviceType rentedDevice, DateTime date, DateTime dueDate) {
        Renter = renter;
        RentedDevice = rentedDevice;
        Date = date;
        DueDate = dueDate;
    }
}
