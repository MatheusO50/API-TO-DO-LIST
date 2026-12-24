using To_Do_List.Models;
using To_Do_List.Interface;
using To_Do_List.DTO;
using Microsoft.EntityFrameworkCore;

namespace To_Do_List.Repository
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) {}
        public DbSet<User> Users { get; set; }
        public DbSet<TaskUser> Tasks { get; set; }

    }
    public class TaskRepository : IRepository<TaskUser, TaskDto>
    {
        private readonly DataContext _context;
        public TaskRepository(DataContext context) { _context = context ;}
        public TaskDto AddItem(TaskUser item)
        {
            try
            {
                var task = _context.Tasks.Add(item);
                _context.SaveChanges();    
            }catch(Exception e)
            {
                Console.WriteLine($"Error {e} !!!");
            }

            return new TaskDto
            {
                Id = item.Id,
                Name = item.Name,
                IsStarted = item.IsStarted,
                IsEnd = item.IsEnd,
                IsCompleted = item.IsCompleted
            };
        }

        public TaskDto GetItem(long id)
        {
            var task = _context.Tasks.Find(id);
            if(task is null) throw new ArgumentNullException("ERROR!!!Value is NUll!!");

            return new TaskDto
            {
                Id = task.Id,
                Name = task.Name,
                IsStarted = task.IsStarted,
                IsEnd = task.IsEnd,
                IsCompleted = task.IsCompleted
            };
        }

        public IEnumerable<TaskDto> GetAll()
        {
            return _context.Tasks.Select(x => new TaskDto
            {
                Id = x.Id,
                Name = x.Name,
                IsStarted = x.IsStarted,
                IsEnd = x.IsEnd,
                IsCompleted = x.IsCompleted
            });
        }

        public void RemoveItem(long id)
        {
            var task = _context.Tasks.Find(id);
            try
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
            }catch(Exception e)
            {
                Console.WriteLine($"ERROR!!!{e}");
            }
        }

        public void UpdateItem(TaskDto item)
        {
            var task = _context.Tasks.Find(item.Id);
            if(task is null) throw new ArgumentNullException();
            task.Name = item.Name;
            task.IsStarted = item.IsStarted;
            task.IsEnd = item.IsEnd;
            task.IsCompleted = item.IsCompleted;
            try{_context.SaveChanges();}
            catch(Exception e) {Console.WriteLine(e);}
        }
            
        public bool ExistItem(TaskUser item)
        {
            if(_context.Tasks.Any(x => x.Id == item.Id)) return true;
            return false;    
        }
    }
    

    public class UserRepository : IRepository<User,UserDto>
    {
        private readonly DataContext _context;
        
        public UserRepository(DataContext context) {_context = context;}

        public UserDto AddItem(User item) 
        {
            item.Passwordhash = BCrypt.Net.BCrypt.HashPassword(item.Passwordhash);
            _context.Users.Add(item);
            _context.SaveChanges();
            return new UserDto
            {
                Id = item.Id,
                Name = item.Name,
                Adress = item.Adress,
                Email = item.Email
            };
        }
        public UserDto GetItem(long id)
        {
            var user = _context.Users.Find(id);
            return new UserDto
            {
              Id = user!.Id,
              Name = user.Name,
              Adress = user.Adress,
              Email = user.Email  
            };
        }
        public IEnumerable<UserDto> GetAll()
        {
            return _context.Users.Select(x => new UserDto
            {
                Id = x.Id,
                Name = x.Name,
                Adress = x.Adress,
                Email = x.Email
            });
        }
        public void RemoveItem(long id)
        {
            var user = _context.Users.Find(id);
            try
            {
                _context.Users.Remove(user!);
                _context.SaveChanges();    
            } catch(Exception ex) {Console.WriteLine(ex);}
        }
        public void UpdateItem(UserDto item)
        {
            var user = _context.Users.Find(item.Id);
            user!.Id = item.Id;
            user.Name = item.Name;
            user.Adress = item.Adress;
            user.Email = item.Email;
            try{ _context.SaveChanges();}
            catch(Exception ex) {Console.WriteLine(ex);}
        }

        public bool ExistItem(User item)
        {
            if(_context.Users.Any(x => x.Id == item.Id)) return true;
            return false;    
        }
    }
}