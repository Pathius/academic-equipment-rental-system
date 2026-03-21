using APBD_Cw1_S29965.Models.Rental;
using DeviceType = APBD_Cw1_S29965.Models.Device.Device;
using UserType = APBD_Cw1_S29965.Models.User.User;

namespace APBD_Cw1_S29965.Services.Rental;

public interface IRentalService
{
    void Clear();
    void RentDevice(UserType user, DeviceType device, DateTime dueDate);
    RentalReturnResult ReturnDevice(Guid rentalRecordId);
    List<RentalRecord> GetUserActiveRentals(UserType user);
    List<RentalRecord> GetUserOverdueRentals(UserType user);
    List<RentalRecord> GetAllOverdueRentals();
    List<RentalRecord> GetAll();
    void LoadRental(RentalRecord rental);
    RentalReport GenerateReport();
}
