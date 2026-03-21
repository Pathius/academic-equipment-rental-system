namespace APBD_Cw1_S29965.Models.Rental;

public class RentalReturnResult
{
    public required string DeviceName { get; set; }
    public required string UserName { get; set; }
    public decimal Penalty { get; set; }
}
