using HomeWork3.Interface;

namespace HomeWork3.@class
{
    internal class FileLogger : ILogger
    {
        private string path = "log.txt";
        public void Log(string message)
        {
            var log = $"{DateTime.Now:HH:mm:ss} | INFO | {message}";
            File.AppendAllText(path, log + "\n");
        }
        public void LogError(string message)
        {
            var log = $"{DateTime.Now:HH:mm:ss} | ERROR | {message}";
            File.AppendAllText(path, log + "\n");
        }
    }

}
