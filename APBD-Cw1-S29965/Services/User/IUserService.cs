using UserType = APBD_Cw1_S29965.Models.User.User;

namespace APBD_Cw1_S29965.Services.User;

public interface IUserService
{
    void Clear();
    void AddUser(UserType user);
    void RemoveUser(UserType user);
    List<UserType> GetAll();
}