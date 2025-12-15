using KrestykyNulyky.Service.Views;

namespace KrestykyNulyky.Service.Base;

// Бізнес-логіка роботи з користувачем
public interface IUserService
{
    void Register(UserDTO user, string password);
    UserDTO Login(string email, string password);
    List<UserDTO> GetAllUsers();
}