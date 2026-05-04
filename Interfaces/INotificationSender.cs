using SimpleNotificationSystem.Models;

namespace SimpleNotificationSystem.Interfaces;

internal interface INotificationSender
{
    public void SendNotification( User user, Notification notification);
}