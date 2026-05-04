using SimpleNotificationSystem.Models;
using SimpleNotificationSystem.Interfaces;
namespace SimpleNotificationSystem.Services;

//Method1:
/*
public class NotificationService
{
    private EmailService _emailService = new EmailService();
    private SmsService _smsService = new SmsService();

    public void sendEmail(User user, Notification notification)
    {
        _emailService.SendNotification(user, notification);
    }

    public void sendSms(User user, Notification notification)
    {
        _smsService.SendNotification(user, notification);
    }
}
*/
/*
   This is not a good way of writing code because NotificationService is tightly coupled
   with EmailService and SmsService.
   
   If a new notification type like WhatsApp is added in the future,
   we must modify this class by adding new methods and dependencies.
   
   This violates the Open-Closed Principle, which states that a class
   should be open for extension but closed for modification.
   
   Therefore, this is not a good way to code.
*/

//Method 2:

internal class NotificationService
   {
       private  INotificationSender _sender;
   
       public NotificationService (INotificationSender sender)
       {
           _sender = sender;
       }
   
       public void Notify (User user, Notification notification)
       {
           _sender.SendNotification(user, notification);
       }
   }
   
   /*
   In the method2,
   The class Notificationservice doesnt know what type of services available also.
   if we add new type like whatsapp we no need to change the notificationservice we can simply add 
   the whatsapp class which implements the interface and done.
   */