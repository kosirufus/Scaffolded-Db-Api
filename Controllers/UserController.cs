using Microsoft.AspNetCore.Mvc;
using ScaffoldedDbApi.Models;

namespace ScaffoldedDbApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUser _service; //my service interface

        public UserController(IUser service) // "service" can be named anything, an instace of user service is created and passed to the constructor as service
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult ListUsers()
        {
            try
            {
                var users = _service.ListUsers();
                return Ok(users);
            }
            catch (Exception ex) //stores the error message in a variable called "ex" and returns a response with a status code of 500 (Internal Server Error) along with the error message.
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
