namespace APBD_Cw1_S29965.Models.User;

public abstract class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; }
    public string Surname { get; set; }
    public int RentalLimit { get; protected set; }
    
    protected  User(string name,  string surname) {
        Name = name;
        Surname = surname;
    }
}