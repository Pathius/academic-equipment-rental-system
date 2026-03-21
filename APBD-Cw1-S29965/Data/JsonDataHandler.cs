using System.Text.Json;
using APBD_Cw1_S29965.DTO;
using APBD_Cw1_S29965.Enums;
using APBD_Cw1_S29965.Models.Device;
using APBD_Cw1_S29965.Models.Rental;
using APBD_Cw1_S29965.Models.User;
using APBD_Cw1_S29965.Services.Devices;
using APBD_Cw1_S29965.Services.Rental;
using APBD_Cw1_S29965.Services.User;
using DeviceType = APBD_Cw1_S29965.Models.Device.Device;
using UserType = APBD_Cw1_S29965.Models.User.User;

namespace APBD_Cw1_S29965.Data;

public class JsonDataHandler
{
    private const string FilePath = "data.json";

    public static void Save(IDeviceService deviceService, IUserService userService, IRentalService rentalService)
    {
        var data = new AppDataDto
        {
            Devices = deviceService.GetAll().Select(MapDeviceToDto).ToList(),
            Users = userService.GetAll().Select(MapUserToDto).ToList(),
            Rentals = rentalService.GetAll().Select(MapRentalToDto).ToList()
        };

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }

    public static void Load(IDeviceService deviceService, IUserService userService, IRentalService rentalService)
    {
        if (!File.Exists(FilePath))
        {
            return;
        }

        var json = File.ReadAllText(FilePath);
        var data = JsonSerializer.Deserialize<AppDataDto>(json);

        if (data is null)
        {
            return;
        }

        deviceService.Clear();
        userService.Clear();
        rentalService.Clear();

        var devices = data.Devices.Select(MapDtoToDevice).ToList();
        var users = data.Users.Select(MapDtoToUser).ToList();

        foreach (var device in devices)
        {
            deviceService.AddDevice(device);
        }

        foreach (var user in users)
        {
            userService.AddUser(user);
        }

        foreach (var rentalDto in data.Rentals)
        {
            var rental = MapDtoToRental(rentalDto, users, devices);
            rentalService.LoadRental(rental);
        }
    }

    private static DeviceDto MapDeviceToDto(DeviceType device)
    {
        var dto = new DeviceDto
        {
            Id = device.Id,
            Name = device.Name,
            Status = device.Status,
            UnavailabilityReason = device.UnavailabilityReason
        };

        switch (device)
        {
            case Laptop laptop:
                dto.Type = "laptop";
                dto.Brand = laptop.Brand;
                dto.OperatingSystem = laptop.OperatingSystem;
                break;
            case Camera camera:
                dto.Type = "camera";
                dto.Megapixels = camera.Megapixels;
                dto.HasStabilization = camera.HasStabilization;
                break;
            case Projector projector:
                dto.Type = "projector";
                dto.Lumens = projector.Lumens;
                dto.IsMountable = projector.IsMountable;
                break;
        }

        return dto;
    }

    private static UserDto MapUserToDto(UserType user)
    {
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Type = user is Student ? "student" : "employee"
        };
    }

    private static DeviceType MapDtoToDevice(DeviceDto dto)
    {
        DeviceType device = dto.Type switch
        {
            "laptop" => new Laptop(dto.Name, dto.Status, dto.Brand ?? LaptopBrand.Lenovo, dto.OperatingSystem ?? LaptopOperatingSystem.Windows),
            "camera" => new Camera(dto.Name, dto.Status, dto.HasStabilization ?? false, dto.Megapixels ?? 0),
            "projector" => new Projector(dto.Name, dto.Status, dto.IsMountable ?? false, dto.Lumens ?? 0),
            _ => throw new Exception($"Unknown device type: {dto.Type}")
        };

        device.Id = dto.Id;
        device.UnavailabilityReason = dto.UnavailabilityReason;
        return device;
    }

    private static UserType MapDtoToUser(UserDto dto)
    {
        UserType user = dto.Type switch
        {
            "student" => new Student(dto.Name, dto.Surname),
            "employee" => new Employee(dto.Name, dto.Surname),
            _ => throw new Exception($"Unknown user type: {dto.Type}")
        };

        user.Id = dto.Id;
        return user;
    }

    private static RentalRecordDto MapRentalToDto(RentalRecord rental)
    {
        return new RentalRecordDto
        {
            Id = rental.Id,
            RenterId = rental.Renter.Id,
            DeviceId = rental.RentedDevice.Id,
            Date = rental.Date,
            DueDate = rental.DueDate,
            ReturnDate = rental.ReturnDate
        };
    }

    private static RentalRecord MapDtoToRental(RentalRecordDto dto, List<UserType> users, List<DeviceType> devices)
    {
        var renter = users.First(user => user.Id == dto.RenterId);
        var device = devices.First(device => device.Id == dto.DeviceId);

        return new RentalRecord(renter, device, dto.Date, dto.DueDate)
        {
            Id = dto.Id,
            ReturnDate = dto.ReturnDate
        };
    }
}
