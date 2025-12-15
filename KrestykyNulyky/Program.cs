using System.Text;
using KrestykyNulyky.Entities; 
using KrestykyNulyky.Repository;
using KrestykyNulyky.Service;
using KrestykyNulyky.Service.Views;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var context = new DbContext();
    
        var userRepo = new UserRepository(context);
        var gameRepo = new GameRepository(context);

        var userService = new UserService(userRepo);
        var gameService = new GameService(gameRepo, userRepo);

        Console.WriteLine("Хрестики-нулики");
        Console.WriteLine("1 - Реєстрація");
        Console.WriteLine("2 - Вхід");
        var choice = Console.ReadLine();

        UserDTO user;

        try
        {
            if (choice == "1")
            {
                Console.Write("Імʼя: ");
                string name = Console.ReadLine();
                Console.Write("Email: ");
                string email = Console.ReadLine();
                Console.Write("Пароль: ");
                string pass = Console.ReadLine();

                userService.Register(new UserDTO { Name = name, Email = email }, pass);
                Console.WriteLine("Успішна реєстрація! Виконується вхід...");
                user = userService.Login(email, pass);
            }
            else
            {
                Console.Write("Email: ");
                string email = Console.ReadLine();
                Console.Write("Пароль: ");
                string pass = Console.ReadLine();
                user = userService.Login(email, pass);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return; // Зупиняємо програму, якщо вхід не вдався
        }

        while (true)
        {
            Console.WriteLine("\nОберіть дію:");
            Console.WriteLine("1 - Зіграти");
            Console.WriteLine("2 - Рейтинг");
            Console.WriteLine("3 - Історія ігор");
            Console.WriteLine("0 - Вихід");

            string cmd = Console.ReadLine();

            if (cmd == "1")
            {
               
                gameService.PlayGame(user.Id);
            }
            else if (cmd == "2")
            {
                Console.WriteLine("Рейтинг: " + userService.GetRating(user.Email));
            }
            else if (cmd == "3")
            {
                var history = gameService.GetGameHistory(user.Id);

                Console.WriteLine("--- Історія ігор ---");
                foreach (var h in history)
                {
                    Console.WriteLine($"{h.PlayedAt} — {h.Result}");
                }
            }
            else if (cmd == "0")
            {
                break;
            }
        }
    }
}
