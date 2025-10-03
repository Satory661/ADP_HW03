namespace ADP_HW03;
    public interface INotificationSender
    {
        void Send(string content);
    }

    // Email отправитель
    public class EmailSender : INotificationSender
    {
        public void Send(string content)
        {
            Console.WriteLine(content);
        }
    }

    // SMS отправитель
    public class SmsSender : INotificationSender
    {
        public void Send(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }
    }

    // Сервис уведомлений
    public class NotificationService
    {
        private readonly List<INotificationSender> _senders;

        public NotificationService(List<INotificationSender> senders)
        {
            _senders = senders;
        }

        public void SendNotification(string message)
        {
            foreach (var sender in _senders)
            {
                sender.Send(message);
            }
        }
    }

    // Пример использования
    internal class Program
    {
        static void Main(string[] args)
        {
            var senders = new List<INotificationSender>
            {
                new EmailSender(),
                new SmsSender()
            };

            var notificationService = new NotificationService(senders);
            notificationService.SendNotification("Test message via DIP example");
        }
    }
}