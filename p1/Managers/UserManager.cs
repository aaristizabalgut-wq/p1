using project1MVC.Context;
using project1MVC.Models;
using project1MVC.Models.Entities;
using project1MVC.Utilities;

namespace project1MVC.Managers
{
    public class UserManager(AppDbContext _dbContext)
    {
        public UserVM Login(LoginVM viewModel)
        {
            var found = _dbContext.Users.Where(item =>
            item.Email == viewModel.Email &&
            item.Password == Sha256Hasher.ComputeHash(viewModel.Password)
            ).FirstOrDefault();
            var user = new UserVM();
            if (found != null)
            {
                user.UserId = found.UserId;
                user.FullName = found.FullName;
                user.Email = found.Email;

            }
            return user;
        }
        public int Register(UserVM viewModel)
        {
            if (viewModel.Password != viewModel.RepeatPassword)
                throw new InvalidOperationException("The passwords are not the same");

            var foundEmail = _dbContext.Users.Any(i => i.Email == viewModel.Email);
            if (foundEmail)
            
                throw new InvalidOperationException("The email adress is already registered");

                var entity = new User
                {
                    FullName = viewModel.FullName,
                    Email = viewModel.Email,
                    Password = Sha256Hasher.ComputeHash(viewModel.Password)
                };
                _dbContext.Users.Add(entity);
                var affected_rows = _dbContext.SaveChanges();
                return affected_rows;

            }
        }
    }
