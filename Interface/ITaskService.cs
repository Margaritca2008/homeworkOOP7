namespace ConsoleApp1
{
    public interface ITaskService
    {
        public void CreateTask(string description);
        public void DeleteTask(int id);
        public void CompleteTask(int id);
        public List<TaskItem> ListTasks();
    }
}