using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using To_Do_List.DTO;
using To_Do_List.Models;
using To_Do_List.Service;

namespace To_Do_List.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    public class TaskController : ControllerBase
    {
        private readonly TaskService _taskService;
        public TaskController(TaskService taskService) { _taskService = taskService; }

        [HttpPost("CreateTask")]
        [Authorize]
        public ActionResult<TaskDto> CreateTask(TaskUser item)
        {
            try
            {
                var task = _taskService.AddTask(item);
                return Ok(task);    
            }catch(Exception e) { return BadRequest(e);}
        }

        [HttpGet("{id}")]
        [Authorize]
        public ActionResult<TaskDto> GetTask(long id)
        {
            try
            {
                TaskDto task = _taskService.GetTask(id);
                return Ok(task);    
            }catch(Exception e) { return BadRequest(e);}
        }

        [HttpGet("GetAllTasks")]
        [Authorize]
        public ActionResult<IEnumerable<TaskDto>> GetAllTasks() => Ok(_taskService.GetAllTasks());

        [HttpDelete]
        [Authorize]
        public ActionResult RemoveTask(long id)
        {
            try
            {
                 _taskService.RemoveTask(id);
                return Ok();     
            }catch(Exception e) {return BadRequest();}
        }

        [HttpPut]
        [Authorize]
        public ActionResult UpdateTask(TaskDto item)
        {
            try
            {
                _taskService.UpdateItem(item);
                return Ok();
            } catch(Exception e) {return BadRequest(e);}
        }
    }

}