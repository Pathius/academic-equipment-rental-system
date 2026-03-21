namespace APBD_Cw1_S29965.DTO;

public class RentalRecordDto
{
    public Guid Id { get; set; }
    public Guid RenterId { get; set; }
    public Guid DeviceId { get; set; }
    public DateTime Date { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}
