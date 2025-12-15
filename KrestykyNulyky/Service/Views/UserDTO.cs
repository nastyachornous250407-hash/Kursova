namespace KrestykyNulyky.Service.Views;

// DTO користувача (для передачі даних)
public class UserDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public int Rating { get; set; }
}