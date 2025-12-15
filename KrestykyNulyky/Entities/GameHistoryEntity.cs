namespace KrestykyNulyky.Entities;

// Історія ходів гри
public class GameHistoryEntity
{
    public int Id { get; set; }        // ID запису
    public int GameId { get; set; }    // До якої гри належить
    public string MovesLog { get; set; } // Лог ходів
}