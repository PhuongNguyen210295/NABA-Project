using BlogAPI.Data;
using BlogAPI.Models.UserModels;
using Microsoft.AspNetCore.Mvc;

namespace BlogAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepo _userRepo;

        public UsersController(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        // GET api/users
        [HttpGet]
        public IEnumerable<UserGetMany> GetUsers()
        {
            return _userRepo.GetUsers();
        }

        // GET api/users/abc
        [HttpGet("{userId}")]
        public ActionResult<UserGetOne> GetUser(string userId)
        {
            var user = _userRepo.GetUser(userId);
            if (user == null)
            {
                return NotFound();
            }
            return user;
        }

        // POST api/users
        [HttpPost]
        public ActionResult<UserGetOne> NewUser(NewUserRequest newUserRequest)
        {
            if (_userRepo.GetUser(newUserRequest.UserId) != null)
            {
                return Conflict($"User '{newUserRequest.UserId}' already exists.");
            }

            var savedUser = _userRepo.NewUser(newUserRequest);
            return CreatedAtAction(nameof(GetUser), new { userId = savedUser.UserId }, savedUser);
        }

        // PATCH api/users/abc
        [HttpPatch("{userId}")]
        public ActionResult<UserGetOne> ChangeUser(string userId, ChangeUserRequest changeUserRequest)
        {
            if (_userRepo.GetUser(userId) == null)
            {
                return NotFound();
            }

            var savedUser = _userRepo.ChangeUser(userId, changeUserRequest);
            if (savedUser == null)
            {
                return NotFound();
            }
            return savedUser;
        }

        // DELETE api/users/abc  (also deletes the user's posts)
        [HttpDelete("{userId}")]
        public ActionResult DeleteUser(string userId)
        {
            if (_userRepo.GetUser(userId) == null)
            {
                return NotFound();
            }
            _userRepo.DeleteUser(userId);
            return NoContent();
        }
    }
}
