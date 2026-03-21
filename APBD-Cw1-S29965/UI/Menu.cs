using APBD_Cw1_S29965.Data;
using APBD_Cw1_S29965.Demo;
using APBD_Cw1_S29965.Enums;
using APBD_Cw1_S29965.Models.Device;
using APBD_Cw1_S29965.Models.User;
using APBD_Cw1_S29965.Services.Devices;
using APBD_Cw1_S29965.Services.Rental;
using APBD_Cw1_S29965.Services.User;
using DeviceType = APBD_Cw1_S29965.Models.Device.Device;

namespace APBD_Cw1_S29965.UI;

public class Menu
{
    private readonly IDeviceService _deviceService;
    private readonly IUserService _userService;
    private readonly IRentalService _rentalService;
    private readonly ConsoleUI _ui;
    private readonly DemoScenario _demo;

    public Menu(IDeviceService deviceService, IUserService userService, IRentalService rentalService, ConsoleUI ui, DemoScenario demo)
    {
        _deviceService = deviceService;
        _userService = userService;
        _rentalService = rentalService;
        _ui = ui;
        _demo = demo;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("------- ACADEMIC RENTAL SYSTEM ------");
            Console.WriteLine("--- Devices ---");
            Console.WriteLine("1)  Add device");
            Console.WriteLine("2)  Show all devices");
            Console.WriteLine("3)  Show available devices");
            Console.WriteLine("4)  Mark device as unavailable");
            Console.WriteLine("--- Users ---");
            Console.WriteLine("5)  Add user");
            Console.WriteLine("--- Rentals ---");
            Console.WriteLine("6)  Rent device");
            Console.WriteLine("7)  Return device");
            Console.WriteLine("8)  Show active rentals for user");
            Console.WriteLine("9)  Show overdue rentals");
            Console.WriteLine("10) Generate report");
            Console.WriteLine("--- Other ---");
            Console.WriteLine("11) Run demo scenario");
            Console.WriteLine("12) Save data");
            Console.WriteLine("13) Load data");
            Console.WriteLine("0)  Exit");
            Console.Write("Select option: ");

            var input = Console.ReadLine();

            try
            {
                switch (input)
                {
                    case "1": AddDevice(); break;
                    case "2": _ui.PrintAllDevices(_deviceService.GetAll()); break;
                    case "3": _ui.PrintAvailableDevices(_deviceService.GetAvailable()); break;
                    case "4": MarkDeviceUnavailable(); break;
                    case "5": AddUser(); break;
                    case "6": RentDevice(); break;
                    case "7": ReturnDevice(); break;
                    case "8": ShowActiveRentals(); break;
                    case "9": _ui.PrintOverdueRentals(_rentalService.GetAllOverdueRentals()); break;
                    case "10": _ui.PrintReport(_rentalService.GenerateReport()); break;
                    case "11": _demo.Run(); break;
                    case "12":
                        JsonDataHandler.Save(_deviceService, _userService, _rentalService);
                        Console.WriteLine("Data saved to data.json");
                        break;
                    case "13":
                        JsonDataHandler.Load(_deviceService, _userService, _rentalService);
                        Console.WriteLine("Data loaded from data.json");
                        break;
                    case "0": return;
                    default: Console.WriteLine("Invalid option"); break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }
    }

    private void AddDevice()
    {
        Console.WriteLine("Select device type");
        Console.WriteLine("1. Laptop  2. Camera  3. Projector");
        var type = Console.ReadLine();

        Console.Write("Insert name of device: ");
        var name = Console.ReadLine() ?? "";

        switch (type)
        {
            case "1":
                Console.WriteLine("Brand: 1. Lenovo  2. Apple  3. Asus  4. HP");
                var brand = Console.ReadLine() switch
                {
                    "1" => LaptopBrand.Lenovo,
                    "2" => LaptopBrand.Apple,
                    "3" => LaptopBrand.Asus,
                    "4" => LaptopBrand.HP,
                    _ => LaptopBrand.Lenovo
                };
                Console.WriteLine("OS: 1. Windows  2. Linux  3. MacOS");
                var operatingSystem = Console.ReadLine() switch
                {
                    "1" => LaptopOperatingSystem.Windows,
                    "2" => LaptopOperatingSystem.Linux,
                    "3" => LaptopOperatingSystem.MacOS,
                    _ => LaptopOperatingSystem.Windows
                };
                _deviceService.AddDevice(new Laptop(name, DeviceStatus.Available, brand, operatingSystem));
                break;
            case "2":
                Console.Write("Megapixels: ");
                var megapixels = double.Parse(Console.ReadLine() ?? "0");
                Console.Write("Has stabilization (y/n): ");
                var hasStabilization = Console.ReadLine()?.ToLower() == "y";
                _deviceService.AddDevice(new Camera(name, DeviceStatus.Available, hasStabilization, megapixels));
                break;
            case "3":
                Console.Write("Lumens: ");
                var lumens = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Is mountable (y/n): ");
                var isMountable = Console.ReadLine()?.ToLower() == "y";
                _deviceService.AddDevice(new Projector(name, DeviceStatus.Available, isMountable, lumens));
                break;
            default:
                Console.WriteLine("Invalid device type");
                return;
        }
        Console.WriteLine("Device added");
    }

    private void AddUser()
    {
        Console.WriteLine("User type: 1. Student  2. Employee");
        var type = Console.ReadLine();

        Console.Write("Name: ");
        var name = Console.ReadLine() ?? "";
        Console.Write("Surname: ");
        var surname = Console.ReadLine() ?? "";

        switch (type)
        {
            case "1":
                _userService.AddUser(new Student(name, surname));
                break;
            case "2":
                _userService.AddUser(new Employee(name, surname));
                break;
            default:
                Console.WriteLine("Invalid user type");
                return;
        }
        Console.WriteLine("User added");
    }

    private void RentDevice()
    {
        var users = _userService.GetAll();
        var devices = _deviceService.GetAvailable();

        if (users.Count == 0 || devices.Count == 0)
        {
            Console.WriteLine("No users or available devices");
            return;
        }

        Console.WriteLine("Select user:");
        for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {users[i].Name} {users[i].Surname}");   
        }

        var userIndex = int.Parse(Console.ReadLine() ?? "0") - 1;

        Console.WriteLine("Select device:");
        for (int i = 0; i < devices.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {devices[i].Name}");
        }

        var deviceIndex = int.Parse(Console.ReadLine() ?? "0") - 1;

        Console.Write("Due date (days from now): ");
        var days = int.Parse(Console.ReadLine());

        _rentalService.RentDevice(users[userIndex], devices[deviceIndex], DateTime.Now.AddDays(days));
        Console.WriteLine($"Rented: {devices[deviceIndex].Name} -> {users[userIndex].Name} {users[userIndex].Surname}");
    }

    private void ReturnDevice()
    {
        var users = _userService.GetAll();

        Console.WriteLine("Select user:");
        for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {users[i].Name} {users[i].Surname}");
        }

        var userIndex = int.Parse(Console.ReadLine() ?? "0") - 1;
        var activeRentals = _rentalService.GetUserActiveRentals(users[userIndex]);

        if (activeRentals.Count == 0)
        {
            Console.WriteLine("No active rentals for this user");
            return;
        }

        Console.WriteLine("Select rental to return:");
        for (int i = 0; i < activeRentals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {activeRentals[i].RentedDevice.Name} | Due: {activeRentals[i].DueDate:yyyy-MM-dd}");
        }

        var rentalIndex = int.Parse(Console.ReadLine() ?? "0") - 1;
        var result = _rentalService.ReturnDevice(activeRentals[rentalIndex].Id);
        _ui.PrintReturnInfo(result);
    }

    private void MarkDeviceUnavailable()
    {
        var devices = _deviceService.GetAll();

        Console.WriteLine("Select device:");
        for (int i = 0; i < devices.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {devices[i].Name} | Status: {devices[i].Status}");
        }

        var deviceIndex = int.Parse(Console.ReadLine() ?? "0") - 1;

        Console.WriteLine("Reason: 1. Damaged  2. InService  3. Rented");
        var reason = Console.ReadLine() switch
        {
            "1" => DeviceUnavailabilityReason.Damaged,
            "2" => DeviceUnavailabilityReason.InService,
            "3" => DeviceUnavailabilityReason.Rented,
            _ => DeviceUnavailabilityReason.Damaged
        };

        _deviceService.SetStatus(devices[deviceIndex].Id, DeviceStatus.Unavailable, reason);
        Console.WriteLine($"Device {devices[deviceIndex].Name} marked as unavailable");
    }

    private void ShowActiveRentals()
    {
        var users = _userService.GetAll();

        Console.WriteLine("Select user:");
        for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {users[i].Name} {users[i].Surname}");
        }

        var userIndex = int.Parse(Console.ReadLine() ?? "0") - 1;
        var user = users[userIndex];
        _ui.PrintActiveRentals($"{user.Name} {user.Surname}", _rentalService.GetUserActiveRentals(user));
    }
}
