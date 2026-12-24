using To_Do_List.DTO;
using To_Do_List.Models;
using To_Do_List.Repository;

namespace To_Do_List.Service
{
    public class TaskService
    {
        private readonly TaskRepository _taskRepository;
        public TaskService(TaskRepository taskRepository) { _taskRepository = taskRepository; }
        public TaskDto AddTask(TaskUser item)
        {
            var task = _taskRepository.AddItem(item);
            return task;
        }
        public TaskDto GetTask(long id)
        {
            var task = _taskRepository.GetItem(id);
            return task;
        }
        public IEnumerable<TaskDto> GetAllTasks() => _taskRepository.GetAll();
        public void RemoveTask(long id) { _taskRepository.RemoveItem(id);}
        public void UpdateItem(TaskDto item) {_taskRepository.UpdateItem(item);}
    }
}