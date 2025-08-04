namespace JwtUso.Model;

public class User
{
    public string Username { get; set; }
    public string Password { get; set; }  // Para testes simples (sem hashing)
    public string Role { get; set; }      // "admin" ou "user"
}
