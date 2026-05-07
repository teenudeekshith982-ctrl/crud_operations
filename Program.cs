using SimpleNotificationSystem.Models;
using SimpleNotificationSystem.Services;
using SimpleNotificationSystem.Repositories;
using System;
namespace SimpleNotificationSystem;

public class Program
{
    public static void Main()
    {
        UserRepository userRepo = new UserRepository();

        while (true)
        {
            Console.WriteLine("------------ Menu ------------");
            Console.WriteLine("\n1. Add User");
            Console.WriteLine("2. GetUser");
            Console.WriteLine("3. GetUsers");
            Console.WriteLine("4. Delete");
            Console.WriteLine("5. Update");
            Console.WriteLine("6. Send Email");
            Console.WriteLine("7. Send SMS");
            Console.WriteLine("8. Exit");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input");
                continue;
            }

            switch (choice)
            {
                case 1:
                {
                    User user = new User();   

                    Console.Write("Please Enter User Name: ");
                    user.Name = Console.ReadLine() ?? "";

                    Console.Write("Please Enter Email: ");
                    user.Email = Console.ReadLine() ?? "";

                    Console.Write("Please Enter Phone: ");
                    user.Phone = Console.ReadLine() ?? "";

                    Console.WriteLine("User is added Successfully");
                    Console.WriteLine(userRepo.Create(user));
                    break;
                }

                case 2:
                {
                    Console.WriteLine("Please Enter the UserId");
                    string id = Console.ReadLine() ?? "";
                    Console.WriteLine(userRepo.GetUser(id));
                    break;
                }

                case 3:
                {
                    var users = userRepo.GetUsers();

                    foreach (var u in users)
                    {
                        Console.WriteLine(u);
                    }
                    break;
                }

                case 4:
                {
                    Console.WriteLine("Please Enter the userId You want to delete");
                    string userid = Console.ReadLine() ?? "";

                    Console.WriteLine("The deleted User");
                    Console.WriteLine(userRepo.Delete(userid));
                    break;
                }

                case 5:
                {
                    Console.WriteLine("Please enter the UserId that you want to update");
                    string userids = Console.ReadLine() ?? "";

                    User user = new User();   

                    Console.Write("Please Enter User Name: ");
                    user.Name = Console.ReadLine() ?? "";

                    Console.Write("Please Enter Email: ");
                    user.Email = Console.ReadLine() ?? "";

                    Console.Write("Please Enter Phone: ");
                    user.Phone = Console.ReadLine() ?? "";

                    Console.WriteLine(userRepo.Update(userids, user));
                    break;
                }

                case 6:
                {
                    Console.Write("Enter Email: ");
                    var emailUser = userRepo.GetUserByEmail(Console.ReadLine() ?? "");

                    if (emailUser == null)
                    {
                        Console.WriteLine("User not found");
                        break;
                    }

                    Console.Write("Message: ");
                    string message = Console.ReadLine() ?? "";
                    DateTime dateTime = DateTime.Now;
                    NotificationService service = new NotificationService(new EmailService());
                    Notification notification = new Notification()
                    {
                        Message = message,
                        SentDate = dateTime,
                    };
                    service.Notify(emailUser, notification); 
                    break;
                }

                case 7:
                {
                    Console.Write("Enter Phone: ");
                    var smsUser = userRepo.GetUserByPhone(Console.ReadLine() ?? "");

                    if (smsUser == null)
                    {
                        Console.WriteLine("User not found");
                        break;
                    }

                    Console.Write("Message: ");
                    string message = Console.ReadLine() ?? "";
                    DateTime date =  DateTime.Now;
                    NotificationService service = new NotificationService(new SmsService());
                    Notification notification = new Notification()
                    {
                        Message = message,
                        SentDate = date,
                    };

                    service.Notify(smsUser, notification); 
                    break;
                }

                case 8:
                    return;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
}