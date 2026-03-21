namespace APBD_Cw1_S29965.Exceptions;

public class RentalLimitExceededException(int limit) : Exception($"User has reached the rental limit of {limit}");
