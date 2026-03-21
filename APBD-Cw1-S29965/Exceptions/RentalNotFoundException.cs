namespace APBD_Cw1_S29965.Exceptions;

public class RentalNotFoundException(Guid id) : Exception($"Rental {id} not found");
