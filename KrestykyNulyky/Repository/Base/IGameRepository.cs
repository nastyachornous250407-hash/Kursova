using KrestykyNulyky.Entities;

namespace KrestykyNulyky.Repository.Base;

public interface IGameRepository
{
    List<GameEntity> Read();
    void Create(GameEntity game);
}