using Microsoft.AspNetCore.Mvc;
using To_Do_List.DTO;
using To_Do_List.Repository;
using To_Do_List.Models;
using To_Do_List.Service;

namespace To_Do_List.Controller
{
    
    [Route("api/[Controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userservice;
        private readonly JwtService _jwtService;
        private readonly DataContext _dataContext;

        public AuthController(JwtService JwtService , DataContext dataContext , UserService userService) 
        { 
            _jwtService = JwtService;
            _dataContext = dataContext;
            _userservice = userService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginUser user)
        {
            var Isuser = _dataContext.Users.First(x => x.Name == user.Name);
            if(Isuser is null || !BCrypt.Net.BCrypt.Verify(user.Password,Isuser.Passwordhash)) return Unauthorized("Name or Password invalid!");
            var token = _jwtService.GenerateToken(user.Name);
            return Ok(new {Token = token} );
        }
    
        [HttpPost("Create_User")]
        public ActionResult<UserDto> PostUser(User new_user)
        {
            var user = _userservice.AddItem(new_user);
            return CreatedAtAction(nameof(GetUser),new{Id=user.Id},user);
        }

        [HttpGet("{id}")]
        public ActionResult<UserDto> GetUser(long id)
        {
            UserDto user = _userservice.GetItem(id);
            return Ok(user);
        }

        [HttpGet]
        public ActionResult<IEnumerable<UserDto>> GetAllUser() => Ok(_userservice.GetAll());

        [HttpPut]
        public ActionResult PutUser(UserDto user) 
        {
            if(user is null) return BadRequest();
            _userservice.UpdateItem(user);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult DelUser(long id) 
        {
            _userservice.RemoveItem(id);
            return NoContent();
        }
    }
}