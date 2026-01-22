using Kursovai.Model;
using Microsoft.EntityFrameworkCore;
using System;

namespace Kursovai.ViewModel.HintAndPassword
{
    public class UserRepository
    {
        public void CreateUser(User user)
        {
            if (string.IsNullOrEmpty(user.Password))
                throw new ArgumentException("Password cannot be empty");

            user.HashPassword();

            using (var context = new DiaryContext())
            {
                context.Users.Add(user);
                context.SaveChanges();
            }
        }
        public async Task<bool> UserExistsAsync(string login)
        {
            using (var context = new DiaryContext())
            {
                return await context.Users.AnyAsync(u => u.Login == login);
            }
        }
        public async Task<User?> GetUserByLoginAsync(string login)
        {
            using (var context = new DiaryContext())
            {
                return await context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Login == login);
            }
        }
        public async Task UpdateUserAsync(User user)
        {
            if (string.IsNullOrEmpty(user.Login))
                throw new ArgumentException("Login cannot be empty");

            using (var context = new DiaryContext())
            {
                var existingUser = await context.Users
                    .FirstOrDefaultAsync(u => u.UserId == user.UserId);

                if (existingUser == null)
                    throw new InvalidOperationException("User not found");

                existingUser.Login = user.Login;
                user.HashPassword();
                existingUser.Password = user.Password;

                existingUser.LastLogin = DateTime.Now;

                await context.SaveChangesAsync();
            }
        }
    }
}
