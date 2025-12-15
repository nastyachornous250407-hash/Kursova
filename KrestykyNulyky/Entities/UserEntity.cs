namespace KrestykyNulyky.Entities;

// Сутність користувача (гравця)
public class UserEntity
{
    public int Id { get; set; }          // Унікальний ідентифікатор
    public string Name { get; set; }     // Імʼя користувача
    public string Email { get; set; }    // Email для входу
    public string Password { get; set; } // Пароль
    public int Rating { get; set; }      // Рейтинг гравця
}