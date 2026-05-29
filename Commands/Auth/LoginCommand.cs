using final_dart.Data;
using final_dart.Models.DTOs;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace final_dart.Commands.Auth
{
    public class LoginCommand
    {
        private readonly ApplicationDbContext _context;

        public LoginCommand(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> ExecuteAsync(LoginRequest dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.Password == dto.Password);

            if (user == null) return "Invalid email or password.";

            return $"Login successful! Welcome, {user.UserName}.";
        }
    }
}