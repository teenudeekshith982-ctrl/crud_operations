namespace SimpleNotificationSystem.Repositories;
using SimpleNotificationSystem.Models;
public class UserRepository
{
    public Dictionary<string,User> users =new Dictionary<string, User>();
    private int _userid = 0;
    public User Create(User user)
    {
        string id =(++_userid).ToString();
        user.UserId = id;
        users.Add(id,user);
        return user;
    }
    public User? GetUser(string Id)
    {
        if (!users.ContainsKey(Id))
        {
            Console.WriteLine("The userId is not Found");
            return null;
        }
        return users[Id];
    }

    public List<User>? GetUsers()
    {
        if(users.Count==0) return null;
        var list=users.Values.ToList();
        return list;
    }

    public User? Delete(string Id)
    {
        var user = users.GetValueOrDefault(Id);
        if (user == null){
            Console.WriteLine("Userid is not found for Delete");
            return null;
        }
        users.Remove(Id);
        return user;
    }

    public User? Update(string Id,User user)
    {
        if(users[Id]==null) {
            Console.WriteLine("the userId is not found for update");
            return null;
        }
        users[Id]=user;
        return user;
    }
    
    public User? GetUserByEmail(string email)
    {
        return users.Values.FirstOrDefault(u => u.Email == email);
    }

    public User? GetUserByPhone(string phone)
    {
        return users.Values.FirstOrDefault(u => u.Phone == phone);
    }
}
