using System.IO;
using System;
namespace ConsoleApp1
{
    public class FileUserInterface : IUserInterface
    {
        string path_out;
        string path_in;
        string[] lines;
        int i;
        public FileUserInterface()
        {
            path_out = "output.txt";
            path_in = "input.txt";
            lines = File.ReadAllLines(path_in);
            i = 0;
        }
        public void DisplayMenu()
        {
            string menu = "Выберите действие:\n" +
              "1. Добавить задачу\n" +
              "2. Просмотреть задачи\n" +
              "3. Удалить задачу\n" +
              "4. Отметить задачу как выполненную\n" +
              "0. Выход\n";
            File.AppendAllText(path_out,  menu);
        }
        public string GetUserInput()
        {
            if (i == lines.Length)
            {
                File.WriteAllText("path_out.txt", string.Empty);
                return null;
            }
            return lines[i++];
        }
        public void ShowMessage(string message)
        {
            File.AppendAllText(path_out,  message + "\n");
        }
    }
}