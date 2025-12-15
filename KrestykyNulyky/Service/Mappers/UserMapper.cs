using KrestykyNulyky.Entities;
using KrestykyNulyky.Service.Views; // Переконайтеся, що тут правильний шлях до UserDTO

namespace KrestykyNulyky.Service.Mappers;

public class UserMapper
{
    public UserDTO Map(UserEntity user)
    {
        return new UserDTO
        {
           
            Id = user.Id,

            Name = user.Name,
            Email = user.Email
        };
    }
}