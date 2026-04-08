using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Web.Data;

namespace Web.Services
{
    public class AuthService
    {
        private readonly QuizContext _context;

        public AuthService(QuizContext context)
        {
            _context = context;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var hash = SHA256Helper(password);
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == hash);
        }

        public async Task<User?> RegisterAsync(string name, string username, string password)
        {
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return null;
            }

            var user = new User
            {
                Name = name,
                Username = username,
                PasswordHash = SHA256Helper(password),
                Role = "User"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteAccountAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Quizzes)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return false;

            // Quizzes deletion will trigger cascade for Questions and Answers 
            // because of configured DeleteBehavior.Cascade in QuizContext
            _context.Quizzes.RemoveRange(user.Quizzes);

            // Manually delete results for this user
            var userIdStr = userId.ToString();
            var results = await _context.UserQuizResults.Where(r => r.UserId == userIdStr).ToListAsync();
            _context.UserQuizResults.RemoveRange(results);

            // Delete the user
            _context.Users.Remove(user);

            await _context.SaveChangesAsync();
            return true;
        }

        private string SHA256Helper(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}
