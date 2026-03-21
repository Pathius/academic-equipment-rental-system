using APBD_Cw1_S29965.Models.Rental;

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
}