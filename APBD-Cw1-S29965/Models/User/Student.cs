namespace APBD_Cw1_S29965.Models.User;

public class Student : User
{
    public Student(string name, string surname) : base(name, surname)
    {
        RentalLimit = 2;
    }
}