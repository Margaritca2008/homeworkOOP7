namespace ConsoleApp1
{
    public interface ITaskRepository
    {
        public void AddTask(TaskItem task);
        public void RemoveTask(int id);
        public void UpdateTask(TaskItem task);
        public List<TaskItem> GetAllTasks();
        public TaskItem GetTaskById(int id);
    }
}