using APBD_Cw1_S29965.Enums;
using APBD_Cw1_S29965.Exceptions;
using APBD_Cw1_S29965.Models.Rental;
using APBD_Cw1_S29965.Services.Devices;
using DeviceType = APBD_Cw1_S29965.Models.Device.Device;
using UserType = APBD_Cw1_S29965.Models.User.User;

namespace APBD_Cw1_S29965.Services.Rental;

public class RentalService : IRentalService
{
    private readonly List<RentalRecord> _rentals = [];
    private readonly IDeviceService _deviceService;

    public RentalService(IDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    public void Clear()
    {
        _rentals.Clear();
    }

    public void RentDevice(UserType user, DeviceType device, DateTime dueDate)
    {
        if (device.Status != DeviceStatus.Available)
        {
            throw new DeviceNotAvailableException(device.Id);
        }

        int activeUserRentalCount = _rentals.Count(rental => rental.Renter == user && rental.ReturnDate is null);

        if (activeUserRentalCount >= user.RentalLimit)
        {
            throw new RentalLimitExceededException(user.RentalLimit);
        }

        var rental = new RentalRecord(user, device, DateTime.Now, dueDate);
        _rentals.Add(rental);
        _deviceService.SetStatus(device.Id, DeviceStatus.Unavailable, DeviceUnavailabilityReason.Rented);
    }

    public RentalReturnResult ReturnDevice(Guid rentalRecordId)
    {
        var rental = _rentals.FirstOrDefault(rental => rental.Id == rentalRecordId);

        if (rental is null)
        {
            throw new RentalNotFoundException(rentalRecordId);
        }

        rental.ReturnDate = DateTime.Now;
        _deviceService.SetStatus(rental.RentedDevice.Id, DeviceStatus.Available);

        return new RentalReturnResult
        {
            DeviceName = rental.RentedDevice.Name,
            UserName = $"{rental.Renter.Name} {rental.Renter.Surname}",
            Penalty = RentalPenaltyCalculator.CalculatePenalty(rental)
        };
    }

    public List<RentalRecord> GetUserActiveRentals(UserType user)
    {
        return _rentals.Where(rental => rental.Renter == user && rental.ReturnDate is null).ToList();
    }

    public List<RentalRecord> GetUserOverdueRentals(UserType user)
    {
        return _rentals
            .Where(rental => rental.Renter == user && rental.ReturnDate is null && rental.DueDate < DateTime.Now)
            .ToList();
    }

    public List<RentalRecord> GetAllOverdueRentals()
    {
        return _rentals
            .Where(rental => rental.ReturnDate is null && rental.DueDate < DateTime.Now)
            .ToList();
    }

    public List<RentalRecord> GetAll()
    {
        return _rentals.ToList();
    }

    public void LoadRental(RentalRecord rental)
    {
        _rentals.Add(rental);
    }

    public RentalReport GenerateReport()
    {
        return new RentalReport
        {
            TotalRentals = _rentals.Count,
            ActiveRentals = _rentals.Count(rental => rental.ReturnDate is null),
            ReturnedRentals = _rentals.Count(rental => rental.ReturnDate is not null),
            OverdueRentals = _rentals.Count(rental => rental.ReturnDate is null && rental.DueDate < DateTime.Now)
        };
    }
}
