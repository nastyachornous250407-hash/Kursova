namespace KrestykyNulyky.Service.Views;

// DTO для передачі історії ігор на рівень UI
public class GameHistoryDTO
{
    public DateTime PlayedAt { get; set; } // Коли була зіграна гра
    public string Result { get; set; }     // Результат гри (Win / Lose / Draw)
}