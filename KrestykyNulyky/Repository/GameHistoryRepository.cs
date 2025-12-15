using KrestykyNulyky.Entities;
using KrestykyNulyky.Repository.Base;

namespace KrestykyNulyky.Repository;

// Репозиторій історії ігор
public class GameHistoryRepository : IGameHistoryRepository
{
    private DbContext _context;

    public GameHistoryRepository(DbContext context)
    {
        _context = context;
    }

    public List<GameHistoryEntity> Read()
    {
        return _context.GameHistories;
    }

    public void Create(GameHistoryEntity history)
    {
        _context.GameHistories.Add(history);
    }
}