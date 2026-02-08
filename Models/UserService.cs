
namespace ScaffoldedDbApi.Models
{
    public class UserService : IUser
    {
        private readonly UserDbContext _UserDb;
        public UserService(UserDbContext UserDb)
        {
            _UserDb = UserDb;
        }
        public IEnumerable<User> ListUsers()
        {
            return _UserDb.Users.OrderBy(b => b.Role);
        }
    }
}
