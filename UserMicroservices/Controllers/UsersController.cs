using Microsoft.AspNetCore.Mvc;
using UserMicroservices.Services.Interface;
using UserMicroservices.Model;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace UserMicroservices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
           _userService = userService;
        }
        // GET: api/<UsersController>
        [HttpGet]
        public IEnumerable<User> Get()
        {
            return _userService.GetUsers();
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public User Get(int id)
        {
            var usr=_userService.GetById(id);
            return usr;
        }

        // POST api/<UsersController>
        [HttpPost]
        public User AddUser(User user)
        {
            _userService.AddUser(user);
            return user;
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public User UpdateUser(User usr)
        {
            return _userService.UpdateUser(usr);
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public bool DeleteUser(int id)
        {
            bool removeusrStat= _userService.DeleteUser(id);
            return removeusrStat;
        }
    }
}
