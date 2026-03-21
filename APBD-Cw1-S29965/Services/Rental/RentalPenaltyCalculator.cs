using APBD_Cw1_S29965.Models.Rental;
using APBD_Cw1_S29965.Models.User;

namespace APBD_Cw1_S29965.Services.Rental;

public static class RentalPenaltyCalculator
{
    private const decimal StudentPenaltyPerDay = 10m;
    private const decimal EmployeePenaltyPerDay = 0m;

    public static decimal CalculatePenalty(RentalRecord rental)
    {
        if (rental.ReturnDate is null || rental.ReturnDate <= rental.DueDate)
        {
            return 0;
        }

        int daysOverdue = (rental.ReturnDate.Value - rental.DueDate).Days;
        decimal rate = rental.Renter is Student ? StudentPenaltyPerDay : EmployeePenaltyPerDay;

        return daysOverdue * rate;
    }
}
