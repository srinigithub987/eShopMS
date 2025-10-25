using UserMicroservices.Model;
using UserMicroservices.Services.Interface;
using UserMicroservices.Data;
using Microsoft.EntityFrameworkCore;
namespace UserMicroservices.Services
{
    public class UserService : IUserService
    {
        private readonly DbContextClass _contextClass;
        public UserService(DbContextClass dbContextClass)
        {
            _contextClass = dbContextClass;
        }
        public User AddUser(User user)
        {
            var usr=_contextClass.Users.Add(user);
            _contextClass.SaveChanges();
            return usr.Entity;
        }

        public bool DeleteUser(int id)
        {
            var filteredData = _contextClass.Users.Where(x => x.UserID == id).FirstOrDefault();
            _contextClass.Users.Remove(filteredData);
            _contextClass.SaveChanges(true);
            return filteredData != null ? true : false; ;

        }

        public User GetById(int id)
        {
            return _contextClass.Users.Where(x => x.UserID == id).FirstOrDefault();

        }

        public IEnumerable<User> GetUsers()
        {
            return _contextClass.Users.ToList();
        }

        public User UpdateUser(User user)
        {
          var updUser=_contextClass.Users.Update(user);
            _contextClass.SaveChanges();
            return updUser.Entity;
        }
    }
}
