using APBD_Cw1_S29965.Models.Rental;
using DeviceType = APBD_Cw1_S29965.Models.Device.Device;

namespace APBD_Cw1_S29965.UI;

public class ConsoleUI
{
    public void PrintReport(RentalReport report)
    {
        Console.WriteLine("------- RENTAL REPORT ------");
        Console.WriteLine($"Total rentals: {report.TotalRentals}");
        Console.WriteLine($"Active rentals: {report.ActiveRentals}");
        Console.WriteLine($"Returned rentals: {report.ReturnedRentals}");
        Console.WriteLine($"Overdue rentals: {report.OverdueRentals}");
        Console.WriteLine("----------------------------");
    }

    public void PrintReturnInfo(RentalReturnResult result)
    {
        Console.WriteLine("------- RENTAL RETURNED ------");
        Console.WriteLine($"Item returned: {result.DeviceName}");
        Console.WriteLine($"Borrower: {result.UserName}");
        if (result.Penalty > 0)
        {
            Console.WriteLine($"Late return penalty: {result.Penalty} PLN");
        }
        Console.WriteLine("----------------------------");
    }

    public void PrintActiveRentals(string userName, List<RentalRecord> rentals)
    {
        Console.WriteLine($"------- ACTIVE RENTALS FOR {userName} ------");
        foreach (var rental in rentals)
        {
            Console.WriteLine($"{rental.RentedDevice.Name} | Due date: {rental.DueDate:yyyy-MM-dd}");
        }
        Console.WriteLine("----------------------------");
    }

    public void PrintAllDevices(List<DeviceType> devices)
    {
        Console.WriteLine("------- ALL DEVICES ------");
        foreach (var device in devices)
        {
            Console.WriteLine($"{device.Name} | Status: {device.Status}");
        }
        Console.WriteLine("----------------------------");
    }

    public void PrintAvailableDevices(List<DeviceType> devices)
    {
        Console.WriteLine("------- AVAILABLE DEVICES ------");
        foreach (var device in devices)
        {
            Console.WriteLine($"{device.Name}");
        }
        Console.WriteLine("----------------------------");
    }

    public void PrintOverdueRentals(List<RentalRecord> rentals)
    {
        Console.WriteLine("------- OVERDUE RENTALS ------");
        foreach (var rental in rentals)
        {
            Console.WriteLine($"{rental.RentedDevice.Name} | Borrower: {rental.Renter.Name} {rental.Renter.Surname} | Due date: {rental.DueDate:yyyy-MM-dd}");
        }
        Console.WriteLine("----------------------------");
    }
}