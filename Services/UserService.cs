using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService
    {
        private readonly List<User> _users;

        public UserService()
        {
            _users = new List<User>
            {
                new User
                {
                    Id = 1,
                    FirstName = "Daniel",
                    LastName = "Ortiz",
                    Email = "daniel@example.com",
                    Department = "IT"
                },
                new User
                {
                    Id = 2,
                    FirstName = "Maria",
                    LastName = "Gomez",
                    Email = "maria@example.com",
                    Department = "HR"
                }
            };
        }

        public List<User> GetAll()
        {
            return _users;
        }

        public User? GetById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public User Add(User user)
        {
            int nextId = _users.Any() ? _users.Max(u => u.Id) + 1 : 1;

            user.Id = nextId;

            _users.Add(user);

            return user;
        }

        public bool Update(int id, User updatedUser)
        {
            var existingUser = GetById(id);

            if (existingUser == null)
            {
                return false;
            }

            existingUser.FirstName = updatedUser.FirstName;
            existingUser.LastName = updatedUser.LastName;
            existingUser.Email = updatedUser.Email;
            existingUser.Department = updatedUser.Department;

            return true;
        }

        public bool Delete(int id)
        {
            var user = GetById(id);

            if (user == null)
            {
                return false;
            }

            _users.Remove(user);

            return true;
        }
    }
}