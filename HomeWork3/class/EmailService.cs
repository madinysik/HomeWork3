using HomeWork3.Interface;

namespace HomeWork3.@class
{
    public class EmailService : INotificationService
    {
        private ILogger logger;
        public EmailService(ILogger logger)
        {
            this.logger = logger;
        }
        public void Send(string message)
        {
            logger.Log("Email отправлен: " + message);
        }
    }
}
