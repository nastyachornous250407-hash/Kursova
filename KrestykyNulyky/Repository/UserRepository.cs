using KrestykyNulyky.Entities;
using KrestykyNulyky.Repository.Base;

namespace KrestykyNulyky.Repository;

// Репозиторій користувачів
public class UserRepository : IUserRepository
{
    private DbContext _context;

    public UserRepository(DbContext context)
    {
        _context = context;
    }

    public List<UserEntity> Read()
    {
        return _context.Users;
    }

    public UserEntity GetById(int id)
    {
        return _context.Users.FirstOrDefault(u => u.Id == id);
    }

    public UserEntity GetByEmail(string email)
    {
        return _context.Users.FirstOrDefault(u => u.Email == email);
    }

    public void Create(UserEntity user)
    {
        _context.Users.Add(user);
    }

    public void Update(UserEntity user)
    {
        var existing = GetById(user.Id);
        if (existing != null)
        {
            existing.Rating = user.Rating;
        }
    }
}
