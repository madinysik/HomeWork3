using HomeWork3.Interface;

namespace HomeWork3.@class
{
    public class SmsService : INotificationService
    {
        private ILogger logger;
        public SmsService(ILogger logger)
        {
            this.logger = logger;
        }
        public void Send(string message) 
        {
            if (new Random().Next(2) == 0)
                throw new Exception("Ошибка отправки SMS");

            logger.Log("SMS отправлен: " +  message);
        }
    }
}
