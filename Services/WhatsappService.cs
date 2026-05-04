using SimpleNotificationSystem.Interfaces;
using SimpleNotificationSystem.Models;

namespace SimpleNotificationSystem.Services;

internal class WhatsappService : INotificationSender
{
    public void SendNotification( User user, Notification notification)
    {
        Console.WriteLine($"Sending notification to +91 {user.Phone}");
        Console.WriteLine($"Message: {notification.Message}");
        Console.WriteLine("Sending the message through Whatsapp Service");
    }
}