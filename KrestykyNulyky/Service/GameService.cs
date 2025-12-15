using KrestykyNulyky.Entities;
using KrestykyNulyky.Repository.Base;
using KrestykyNulyky.Service.Base;
using KrestykyNulyky.Service.Mappers;
using KrestykyNulyky.Service.Views;

namespace KrestykyNulyky.Service;

public class GameService : IGameService
{
    private IGameRepository _gameRepository;
    private IUserRepository _userRepository;
    private GameHistoryMapper _mapper;

    public GameService(IGameRepository gameRepository, IUserRepository userRepository)
    {
        _gameRepository = gameRepository;
        _userRepository = userRepository;
        _mapper = new GameHistoryMapper();
    }

    
    public void PlayGame(int userId)
    {
        var user = _userRepository.Read().FirstOrDefault(u => u.Id == userId);
        if (user == null)
        {
            Console.WriteLine("Користувача не знайдено!");
            return;
        }

        // Викликаємо основний метод через Email
        PlayGame(user.Email);
    }

    public List<GameHistoryDTO> GetGameHistory(int userId)
    {
        var user = _userRepository.Read().FirstOrDefault(u => u.Id == userId);
        if (user == null) return new List<GameHistoryDTO>();

        return GetGameHistory(user.Email);
    }

    public void PlayGame(string email)
    {
        var user = _userRepository.Read().FirstOrDefault(u => u.Email == email);
        if (user == null)
        {
            Console.WriteLine("Користувача не знайдено!");
            return;
        }

        char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        int turn = 0;
        bool win = false;

        while (!win && turn < 9)
        {
            PrintBoard(board);

            if (turn % 2 == 0)
            {
                Console.Write("Ваш хід: ");
                if (int.TryParse(Console.ReadLine(), out int moveRaw))
                {
                    int move = moveRaw - 1;
                    if (move >= 0 && move < 9 && board[move] != 'X' && board[move] != 'O')
                        board[move] = 'X';
                    else continue;
                }
                else continue;
            }
            else
            {
                Random rnd = new Random();
                int move;
                do { move = rnd.Next(0, 9); }
                while (board[move] == 'X' || board[move] == 'O');
                board[move] = 'O';
                Console.WriteLine("Комп'ютер зробив хід");
            }

            turn++;
            win = CheckWin(board);
        }

        string result;

        if (win && turn % 2 == 1)
        {
            result = "Win";
            user.Rating += 10;
        }
        else if (win)
        {
            result = "Lose";
        }
        else
        {
            result = "Draw";
            user.Rating += 3;
        }

        _userRepository.Update(user);

        _gameRepository.Create(new GameEntity
        {
            Id = (_gameRepository.Read().Count > 0) ? _gameRepository.Read().Max(g => g.Id) + 1 : 1,
            UserEmail = email,
            Result = result,
            PlayedAt = DateTime.Now
        });

        Console.WriteLine($"Результат гри: {result}");
    }

    public List<GameHistoryDTO> GetGameHistory(string email)
    {
        var user = _userRepository.Read().FirstOrDefault(u => u.Email == email);
        if (user == null) return new List<GameHistoryDTO>();

        return _gameRepository.Read()
            .Where(g => g.UserEmail == email)
            .Select(g => _mapper.Map(g))
            .ToList();
    }

    private void PrintBoard(char[] b)
    {
        Console.WriteLine($"{b[0]}|{b[1]}|{b[2]}");
        Console.WriteLine("-+-+-");
        Console.WriteLine($"{b[3]}|{b[4]}|{b[5]}");
        Console.WriteLine("-+-+-");
        Console.WriteLine($"{b[6]}|{b[7]}|{b[8]}");
    }

    private bool CheckWin(char[] b)
    {
        int[,] wins =
        {
            {0,1,2},{3,4,5},{6,7,8},
            {0,3,6},{1,4,7},{2,5,8},
            {0,4,8},{2,4,6}
        };
        for (int i = 0; i < 8; i++)
            if (b[wins[i, 0]] == b[wins[i, 1]] && b[wins[i, 1]] == b[wins[i, 2]])
                return true;

        return false;
    }
}
