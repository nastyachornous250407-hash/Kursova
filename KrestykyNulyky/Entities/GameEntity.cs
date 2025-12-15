namespace KrestykyNulyky.Entities;

// Сутність гри
public class GameEntity
{
    public int Id { get; set; }          // ID гри
    
    public string UserEmail { get; set; }
    public int UserId { get; set; }      // Гравець
    public string Result { get; set; }   // Win / Lose / Draw
    public DateTime PlayedAt { get; set; } // Дата гри
}