using KrestykyNulyky.Entities;

namespace KrestykyNulyky.Repository;

// Імітація бази даних
public class DbContext
{
    public List<UserEntity> Users { get; set; }
    public List<GameEntity> Games { get; set; }
    public List<GameHistoryEntity> GameHistories { get; set; }

    public DbContext()
    {
        Users = new List<UserEntity>();
        Games = new List<GameEntity>();
        GameHistories = new List<GameHistoryEntity>();
    }
}