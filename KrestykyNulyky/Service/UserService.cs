using KrestykyNulyky.Entities;
using KrestykyNulyky.Repository.Base;
using KrestykyNulyky.Service.Base;
using KrestykyNulyky.Service.Mappers;
using KrestykyNulyky.Service.Views;

namespace KrestykyNulyky.Service;

public class UserService : IUserService
{
    private IUserRepository _userRepository;
    private UserMapper _mapper;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
        _mapper = new UserMapper();
    }

    public List<UserDTO> GetAllUsers()
    {
        return _userRepository.Read()
            .Select(u => _mapper.Map(u))
            .ToList();
    }

    public void Register(UserDTO user, string password)
    {
        if (_userRepository.Read().Any(u => u.Email == user.Email))
            throw new Exception("Користувач вже існує");

        int newId = (_userRepository.Read().Count > 0) ? _userRepository.Read().Max(u => u.Id) + 1 : 1;

        _userRepository.Create(new UserEntity
        {
            Id = newId,
            Name = user.Name,
            Email = user.Email,
            Password = password,
            Rating = 0
        });
    }

    public UserDTO Login(string email, string password)
    {
        var user = _userRepository.Read()
            .FirstOrDefault(u => u.Email == email && u.Password == password);

        if (user == null)
            throw new Exception("Невірні дані");

        return _mapper.Map(user);
    }

    public int GetRating(string email)
    {
        return _userRepository.Read()
            .First(u => u.Email == email).Rating;
    }

    public void UpdateRating(string email, int value)
    {
        var user = _userRepository.Read().First(u => u.Email == email);
        user.Rating += value;
        _userRepository.Update(user);
    }
}