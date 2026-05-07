using HomeWork3.Interface;

namespace HomeWork3.@class
{
    internal class NotificationSender
    {
        private INotificationService service;
        public NotificationSender(INotificationService service)
        {
            this.service = service;
        }
        public void Send(string message)
        {
            service.Send(message);
        }
    }
}
