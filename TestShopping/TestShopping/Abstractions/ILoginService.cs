namespace TestShopping.Abstractions;

public interface ILoginService
{
    public string Login(string username, string password);
}