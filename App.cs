
using Microsoft.Extensions.DependencyInjection;
namespace ConsoleApp1
{
    public class App
    {
        private readonly IUserInterface _ui;
        private readonly ITaskService _taskService;
        private readonly ILogger  _logger;

        public App(IUserInterface ui, ILogger lg, TaskService ts)
        {
            //Зависимости создаются внутри конструктора 
            _logger = lg;
            _ui = ui;
            _taskService = ts;

            // Создание сервиса
        }
        

        public void Run()
        {
            while (true)
            {
                _ui.DisplayMenu();
                var input = _ui.GetUserInput();
                if (input == null) return;
                try
                {
                    switch (input)
                    {
                        case "1":
                            _ui.ShowMessage("Введите описание задачи:");
                            var description = _ui.GetUserInput();
                            _taskService.CreateTask(description);
                            _ui.ShowMessage("Задача добавлена.");
                            _logger.LogInfo("Задача добавлена: " + description);
                            break;
                        case "2":
                            var tasks = _taskService.ListTasks();
                            foreach (var task in tasks)
                            {
                                var status = task.IsCompleted ? "[Выполнена]" : "[Невыполнена]";
                                _ui.ShowMessage($"{task.Id}. {status} {task.Description}");
                            }
                            break;
                        case "3":
                            _ui.ShowMessage("Введите ID задачи для удаления:");
                            if (int.TryParse(_ui.GetUserInput(), out int taskId))
                            {
                                _taskService.DeleteTask(taskId);
                                _ui.ShowMessage("Задача удалена.");
                                _logger.LogInfo("Задача удалена: ID " + taskId);
                            }
                            else
                            {
                                _ui.ShowMessage("Некорректный ID.");
                            }
                            break;
                        case "4":
                            _ui.ShowMessage("Введите ID задачи для отметки как выполненной:");
                            if (int.TryParse(_ui.GetUserInput(), out int completeTaskId))
                            {
                                _taskService.CompleteTask(completeTaskId);
                                _ui.ShowMessage("Задача отмечена как выполненная.");
                                _logger.LogInfo("Задача выполнена: ID " + completeTaskId);
                            }
                            else
                            {
                                _ui.ShowMessage("Некорректный ID.");
                            }
                            break;
                        case "0":
                            return;
                        default:
                            _ui.ShowMessage("Неверный выбор. Попробуйте снова.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message);
                    _ui.ShowMessage("Произошла ошибка: " + ex.Message);
                }
            }
        }
    }



}
