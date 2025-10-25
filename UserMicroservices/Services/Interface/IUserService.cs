using UserMicroservices.Model;
namespace UserMicroservices.Services.Interface
{
    public interface IUserService
    {
        public IEnumerable<User> GetUsers();
        public User GetById(int id);
        public User AddUser(User user);
        public User UpdateUser(User user);
        public bool DeleteUser(int id);
    }
}
