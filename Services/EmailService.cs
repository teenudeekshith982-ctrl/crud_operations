using SimpleNotificationSystem.Interfaces;
using SimpleNotificationSystem.Models;

namespace SimpleNotificationSystem.Services;

internal class EmailService : INotificationSender
{
    public void SendNotification(User user, Notification notification)
    {
        Console.WriteLine($"Sending notification to {user.Email}");
        Console.WriteLine($"Message: {notification.Message}");
        Console.WriteLine("Sending the message through Email Service");
    }
}