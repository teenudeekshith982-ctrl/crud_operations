using SimpleNotificationSystem.Models;
using SimpleNotificationSystem.Services;

namespace SimpleNotificationSystem;

public class Program
{
    public static void Main()
    {
        
        Console.Write("Please Enter user Name: ");
        string name = Console.ReadLine();

        Console.Write("Please Enter user Email: ");
        string email = Console.ReadLine();

        Console.Write("Please Enter user PhoneNumber: ");
        string phone = Console.ReadLine();

        var user = new User 
        {
            Name = name,
            Email = email,
            Phone = phone
        };
        
        Console.Write("Please Enter Message: ");
        string message = Console.ReadLine();

        var notification = new Notification
        {
            Message = message,
            SentDate = DateTime.Now
        };

        
        Console.WriteLine("Choose Service: \n1.Email  \n2.SMS  \n3.Whatsapp");
        string choice = Console.ReadLine();

        NotificationService service;

        if (choice == "1")
        {
            service = new NotificationService(new EmailService());
        }
        else if (choice == "2")
        {
            service = new NotificationService(new SmsService());
        }
        else if (choice == "3")
        {
            service = new NotificationService(new WhatsappService());
        }
        else
        {
            Console.WriteLine("Invalid choice");
            return;
        }

        
        service.Notify(user, notification);
    }
}



