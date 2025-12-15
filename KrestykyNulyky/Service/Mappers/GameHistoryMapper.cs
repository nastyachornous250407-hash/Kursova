using KrestykyNulyky.Entities;
using KrestykyNulyky.Service.Views;

namespace KrestykyNulyky.Service.Mappers;

// Mapper для перетворення історії гри у DTO
public class GameHistoryMapper
{
    public GameHistoryDTO Map(GameEntity game)
    {
        return new GameHistoryDTO
        {
            PlayedAt = game.PlayedAt,
            Result = game.Result
        };
    }
}