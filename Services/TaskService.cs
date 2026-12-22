using To_Do_List.DTO;
using To_Do_List.Repository;

namespace To_Do_List.Service
{
    public class TaskService
    {
        private readonly UserRepository _userRepository;
        public TaskService(UserRepository userRepository) { _userRepository = userRepository; }
        public TaskDto AddTask(Task item)
        {
            try
            {
                var task = _userRepository.
            }
        }
    }
}