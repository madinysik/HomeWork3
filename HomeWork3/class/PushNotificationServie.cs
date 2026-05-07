using HomeWork3.Interface;

namespace HomeWork3.@class
{
    public class PushNotificationService : INotificationService
    {
        private ILogger logger;
        public PushNotificationService(ILogger logger)
        {
            this.logger = logger;
        }
        public void Send(string message)
        {
            logger.Log("Push отправлен: " +  message);
        }
    }
}
