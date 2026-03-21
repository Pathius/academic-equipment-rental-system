using APBD_Cw1_S29965.Data;
using APBD_Cw1_S29965.Services.Devices;
using APBD_Cw1_S29965.Services.Rental;
using APBD_Cw1_S29965.Services.User;
using APBD_Cw1_S29965.UI;

namespace APBD_Cw1_S29965.Demo;

public class DemoScenario
{
    private readonly ConsoleUI _ui;

    public DemoScenario(ConsoleUI ui)
    {
        _ui = ui;
    }

    public void Run()
    {
        Console.WriteLine("------- RUNNING DEMO SCENARIO ------");

        // Demo Scenario will contain local Services - that way we are sure that it won't modify existing data
        var deviceService = new DeviceService();
        var userService = new UserService();
        var rentalService = new RentalService(deviceService);
        DataSeeder.SeedDevices(deviceService);
        DataSeeder.SeedUsers(userService);
        var users = userService.GetAll();
        var devices = deviceService.GetAll();

        // Successful rental
        var student = users[0];
        var laptop = devices[0];
        rentalService.RentDevice(student, laptop, DateTime.Now.AddDays(7));
        Console.WriteLine($"Rented: {laptop.Name} -> {student.Name} {student.Surname}");

        // Invalid operation - renting unavailable device
        try
        {
            var unavailableDevice = devices[3];
            rentalService.RentDevice(student, unavailableDevice, DateTime.Now.AddDays(7));
        }
        catch (Exception e)
        {
            Console.WriteLine($"Expected error: {e.Message}");
        }

        // Invalid operation - exceeding rental limit
        var camera = devices[2];
        rentalService.RentDevice(student, camera, DateTime.Now.AddDays(7));

        try
        {
            var projector = devices[4];
            rentalService.RentDevice(student, projector, DateTime.Now.AddDays(7));
        }
        catch (Exception e)
        {
            Console.WriteLine($"Expected error: {e.Message}");
        }

        // On-time return
        var laptopRental = rentalService.GetUserActiveRentals(student)
            .First(r => r.RentedDevice.Name == "Legion 7 Pro");
        var onTimeReturnResult = rentalService.ReturnDevice(laptopRental.Id);
        _ui.PrintReturnInfo(onTimeReturnResult);

        // Overdue return with penalty
        var projector2 = devices.First(d => d.Name == "Xblitz X-Lumen");
        rentalService.RentDevice(student, projector2, DateTime.Now.AddDays(-3));

        var overdueRental = rentalService.GetUserActiveRentals(student)
            .First(r => r.DueDate < DateTime.Now);
        var overdueReturn = rentalService.ReturnDevice(overdueRental.Id);
        _ui.PrintReturnInfo(overdueReturn);

        // Final report
        _ui.PrintReport(rentalService.GenerateReport());

        Console.WriteLine("------- DEMO SCENARIO FINISHED ------");
    }
}
