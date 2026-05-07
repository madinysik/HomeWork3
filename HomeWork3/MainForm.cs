using HomeWork3.@class;
using HomeWork3.Interface;

namespace HomeWork3
{
    public partial class MainForm : Form
    {
        private EmailService email;
        private SmsService sms;
        private PushNotificationService push;
        private ILogger logger;
        private NotificationSender notificationSender;

        public MainForm(EmailService email, SmsService sms, PushNotificationService push, ILogger logger)
        {
            InitializeComponent();

            this.email = email;
            this.sms = sms;
            this.push = push;
            this.logger = logger;

        }
        private void btnSend_Click(object sender, EventArgs e)
        {
            var channel = cmbChannel.Text;
            var message = txtMessage.Text;
            var time = DateTime.Now.ToString("HH:mm:ss");

            if (string.IsNullOrEmpty(channel))
            {
                MessageBox.Show("Выберите сервис!");
                logger.LogError("Сервис не выбран");
                listLog.Items.Add($"{time} | ERROR | Сервис не выбран");
                return;
            }

            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Введите сообщение!");
                logger.LogError("Пустое сообщение");
                listLog.Items.Add($"{time} | ERROR | Пустое сообщение");
                return;
            }

            INotificationService service = null;

            if (channel == "Email")
                service = email;
            else if (channel == "SMS")
                service = sms;
            else if (channel == "Push")
                service = push;

            try
            {
                notificationSender = new NotificationSender(service);
                notificationSender.Send(message);
                listLog?.Items.Add($"{time} | INFO | {channel} отправлен: {message}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                listLog.Items.Add($"{time} | ERROR | {ex.Message}");
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

            if (message.ToLower() == "момо")
            {
                var form = new Secret();
                form.ShowDialog();
            }
        }
    }
}
