using Models;
using Repositories;
using Helpers;

namespace Services
{
    public class UserService
    {

        private readonly UserRepository _userRepository;

        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public List<User> GetAllUsers()
        {
            return _userRepository.GetUsers();
        }

        public void AddUser(User user)
        {
            _userRepository.AddUser(user);
        }

        public User? GetUserByName(string name)
        {
            User? user = null;
            foreach (var u in _userRepository.GetUsers())
            {
                if (u.Name == name)
                {
                    user = u;
                    break;
                }
            }
            return user;
        }

        // Por que User?
        public User? GetUserById(int id)
        {
            return _userRepository.GetUsers().FirstOrDefault(user => user.Id == id);
        }

        public User? TryLogin(string name, string password)
        {
            string hashedPassword = HashHelper.GenerateHash(password);

            User? user = GetUserByName(name);
            if (user != null && user.Password == hashedPassword)
            {
                return user;
            }
            return null;
        }

    }
}
