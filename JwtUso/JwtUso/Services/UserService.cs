using JwtUso.Model;

namespace JwtUso.Services;

public static class UserService
{
    public static List<User> Users = new()
    {
        new User { Username = "admin", Password = "admin123", Role = "admin" },
        new User { Username = "user", Password = "user123", Role = "user" }
    };

    public static User? Authenticate(string username, string password)
    {
        return Users.FirstOrDefault(u => u.Username == username && u.Password == password);
    }
}
