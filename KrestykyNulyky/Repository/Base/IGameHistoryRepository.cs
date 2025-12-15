using KrestykyNulyky.Entities;

namespace KrestykyNulyky.Repository.Base;

public interface IGameHistoryRepository
{
    List<GameHistoryEntity> Read();
    void Create(GameHistoryEntity history);
}