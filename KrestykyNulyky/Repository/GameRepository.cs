using KrestykyNulyky.Entities;
using KrestykyNulyky.Repository.Base;

namespace KrestykyNulyky.Repository;

// Репозиторій ігор
public class GameRepository : IGameRepository
{
    private DbContext _context;

    public GameRepository(DbContext context)
    {
        _context = context;
    }

    public List<GameEntity> Read()
    {
        return _context.Games;
    }

    public void Create(GameEntity game)
    {
        _context.Games.Add(game);
    }
}
