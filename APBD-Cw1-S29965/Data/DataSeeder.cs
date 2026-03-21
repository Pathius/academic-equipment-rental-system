using APBD_Cw1_S29965.Enums;
using APBD_Cw1_S29965.Models.Device;
using APBD_Cw1_S29965.Models.User;
using APBD_Cw1_S29965.Services.Devices;
using APBD_Cw1_S29965.Services.Rental;
using APBD_Cw1_S29965.Services.User;
using DeviceType = APBD_Cw1_S29965.Models.Device.Device;
using UserType = APBD_Cw1_S29965.Models.User.User;

namespace APBD_Cw1_S29965.Data;

public static class DataSeeder
{
    public static void SeedDevices(IDeviceService deviceService)
    {
        var devices = new List<DeviceType>
        {
            new Laptop("Legion 7 Pro", DeviceStatus.Available, LaptopBrand.Lenovo, LaptopOperatingSystem.Windows),
            new Laptop("MacBook Pro 14 M4", DeviceStatus.Available, LaptopBrand.Apple, LaptopOperatingSystem.MacOS),

            new Camera("Canon XA 60", DeviceStatus.Available, true, 60.0),
            new Camera("Sony 7 III+", DeviceStatus.Unavailable, false, 39.0),

            new Projector("Samsung The Freestyle", DeviceStatus.Available, true, 230),
            new Projector("Xblitz X-Lumen", DeviceStatus.Available, false, 240)
        };

        foreach (var device in devices)
        {
            deviceService.AddDevice(device);
        }
    }

    public static void SeedUsers(IUserService userService)
    {
        var users = new List<UserType>
        {
            new Student("Bartosz", "Urbański"),
            new Student("Mateusz", "Siemek"),
            new Employee("Jan", "Kowalski"),
            new Employee("Jadwiga", "Nowak")
        };

        foreach (var user in users)
        {
            userService.AddUser(user);
        }
    }

    public static void SeedRentals(IRentalService rentalService, IUserService userService, IDeviceService deviceService)
    {
        var users = userService.GetAll();
        var devices = deviceService.GetAvailable();

        rentalService.RentDevice(users[0], devices[0], DateTime.Now.AddDays(5));
        rentalService.RentDevice(users[1], devices[1], DateTime.Now.AddDays(5));
        rentalService.RentDevice(users[2], devices[2], DateTime.Now.AddDays(2));
    }
}
