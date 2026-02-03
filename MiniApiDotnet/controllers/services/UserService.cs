using MiniApiDotnet.Models;

namespace MiniApiDotnet.Services
{
    public class UserService : IUserService
    {
        private static List<User> Users = new()
        {
            new User { Id = 1, Name = "Diana", Email = "diana@test.com" }
        };

        public List<User> GetAll()
        {
            return Users;
        }

        public User? GetById(int id)
        {
            return Users.FirstOrDefault(u => u.Id == id);
        }

        public User Create(User user)
        {
            user.Id = Users.Count + 1;
            Users.Add(user);
            return user;
        }

        public bool Update(int id, User updatedUser)
        {
            var user = GetById(id);
            if (user == null) return false;

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            return true;
        }

        public bool Delete(int id)
        {
            var user = GetById(id);
            if (user == null) return false;

            Users.Remove(user);
            return true;
        }
    }
}
