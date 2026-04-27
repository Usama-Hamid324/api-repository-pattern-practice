using MyFirstApi.Models;
using MyFirstApi.Repositories;
using BCrypt.Net;

namespace MyFirstApi.Services
{
    public class UserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo) => _repo = repo;
        public async Task RegisterAsync(User user, string password)
        {
            // Check if exists (reuse your existing logic)
            if (await _repo.GetByUsernameAsync(user.UserName) != null)
                throw new Exception("Username taken");

            // Hash password before saving
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            user.Role ??= "User";

            await _repo.AddAsync(user);
            await _repo.SaveChangesAsync();
        }

        public async Task<User> LoginAsync(string username, string password)
        {
            var user = await _repo.GetByUsernameAsync(username);

            if (user == null)
                throw new Exception("User not found");

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new Exception("Invalid password");

            return user;
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<User>> GetUsersAsync() => await _repo.GetAllAsync();

        public async Task CreateUserAsync(User user)
        {
            var allUsers = await _repo.GetAllAsync();

            var nameExists = allUsers.Any(s => s.UserName == user.UserName);

            if (nameExists)
            {
                throw new Exception("Name already taken!!");
            }

            // 🔥 DEFAULT ROLE
            if (string.IsNullOrEmpty(user.Role))
            {
                user.Role = "User";
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);


            await _repo.AddAsync(user);
            await _repo.SaveChangesAsync();
        }
        public async Task AssignRoleAsync(int userId, string role)
        {
            var user = await _repo.GetByIdAsync(userId);
        
            if (user == null)
                throw new Exception("User not found");
        
            user.Role = role;
        
            _repo.Update(user);
            await _repo.SaveChangesAsync();
        }
        public async Task UpdateUserAsync(int id, User user)
        {

            var existingUser = await _repo.GetByIdAsync(id);
            if (existingUser != null)
            {
                if (user.Age < 18)
                {
                    throw new Exception("Student ki age 18 saal se kam hai, update nahi kiya ja sakta!");
                }

                existingUser.UserName = user.UserName;
                existingUser.Address = user.Address;
                existingUser.Age = user.Age;

                _repo.Update(existingUser);
                await _repo.SaveChangesAsync();
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user != null)
            {
                _repo.Delete(user);
                await _repo.SaveChangesAsync();
            }
        }
    }

}
