using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using To_Do_List.DTO;

namespace To_Do_List.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    public class TaskController : ControllerBase
    {

        [HttpPost]
        [Authorize]
        public TaskDto<IActionResult> CreateTask()
        {
            
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetData()
        {
            return Ok("Está funcionando");
        }
    }

}