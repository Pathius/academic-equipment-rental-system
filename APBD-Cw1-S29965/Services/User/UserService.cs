using UserType = APBD_Cw1_S29965.Models.User.User;

namespace APBD_Cw1_S29965.Services.User;

public class UserService : IUserService
{
    private readonly List<UserType> _users = [];

    public void Clear()
    {
        _users.Clear();
    }

    public void AddUser(UserType user)
    {
        _users.Add(user);
    }

    public void RemoveUser(UserType user)
    {
        _users.Remove(user);
    }

    public List<UserType> GetAll()
    {
        return _users.ToList();
    }
}