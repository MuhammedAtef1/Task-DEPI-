using System;

public interface IAuthenticationService
{
    bool AuthenticateUser(string username, string password);
    bool AuthorizeUser(string username, string role);
}


public class BasicAuthenticationService : IAuthenticationService
{

    public bool AuthenticateUser(string username, string password)
    {
        // محاكاة: يقبل فقط لو المستخدم admin وكلمة السر 123
        return (username == "admin" && password == "123");
    }

    public bool AuthorizeUser(string username, string role)
    {
        // محاكاة: المستخدم admin لديه صلاحية Manager فقط
        return (username == "admin" && role == "Manager");
    }
}


class Program
{
    static void Main()
    {
        IAuthenticationService authService = new BasicAuthenticationService();

        string user = "admin";
        string pass = "123";

        if (authService.AuthenticateUser(user, pass))
        {
            Console.WriteLine("User authenticated successfully.");

            if (authService.AuthorizeUser(user, "Manager"))
                Console.WriteLine("Access Granted: User is a Manager.");
            else
                Console.WriteLine("Access Denied: Insufficient permissions.");
        }
        else
        {
            Console.WriteLine("Authentication Failed.");
        }
    }
}