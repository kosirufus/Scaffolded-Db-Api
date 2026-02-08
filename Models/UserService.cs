
namespace ScaffoldedDbApi.Models
{
    public class UserService : IUser
    {
        private readonly UserDbContext _UserDb; //declared a private variable "UserDb" to hold the instance of the UserDbContext class, which is used to interact with the database.
        public UserService(UserDbContext UserDb)
        {
            _UserDb = UserDb;
        }
        public IEnumerable<User> ListUsers() //implemented the ListUsers method, which retrieves a list of users from the database and orders them by their role.
        {
            return _UserDb.Users.OrderBy(b => b.Role);
        }
    }
}
