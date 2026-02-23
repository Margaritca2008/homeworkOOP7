namespace ConsoleApp1
{
    public class FileLogger : ILogger
    {
        private string path_logger = "log.txt";
        public void LogInfo(string message)
        {
            File.AppendAllText(path_logger, message + '\n');
        }
        public void LogError(string message)
        {
            File.AppendAllText(path_logger, $"[ERROR]: {message}" + '\n');
        }
    }
}