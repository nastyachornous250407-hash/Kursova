using KrestykyNulyky.Service.Views;

namespace KrestykyNulyky.Service.Base;

// Бізнес-логіка гри "Хрестики-нулики"
public interface IGameService
{
    void PlayGame(int userId);
    List<GameHistoryDTO> GetGameHistory(int userId);
}