namespace APBD_Cw1_S29965.Models.User;

public class Employee : User
{
    public Employee(string name, string surname) : base(name, surname)
    {
        RentalLimit = 5;
    }
}