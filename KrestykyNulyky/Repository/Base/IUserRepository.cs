using KrestykyNulyky.Entities;

namespace KrestykyNulyky.Repository.Base;

public interface IUserRepository
{
    List<UserEntity> Read();
    UserEntity GetById(int id);
    UserEntity GetByEmail(string email);
    void Create(UserEntity user);
    void Update(UserEntity user);
}
