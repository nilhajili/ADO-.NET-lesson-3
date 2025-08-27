using Microsoft.EntityFrameworkCore;
namespace lesson3;
class Program
{
    static void Main()
    {
        using var db = new AppDbContext();

        while (true)
        {
            Console.WriteLine("\nMENU");
            Console.WriteLine("1. Sign Up");
            Console.WriteLine("2. Sign In");
            Console.WriteLine("3. Exit");
            Console.Write("Seçiminiz: ");
            string choice = Console.ReadLine()!;

            if (choice == "1") SignUp(db);
            else if (choice == "2") SignIn(db);
            else if (choice == "3") break;
        }
    }

    static void SignUp(AppDbContext db)
    {
        var user = new Users();
        Console.Write("UserName: "); user.UserName = Console.ReadLine()!;
        Console.Write("Password: "); user.Password = Console.ReadLine()!;
        Console.Write("FirstName: "); user.FirstName = Console.ReadLine()!;
        Console.Write("LastName: "); user.LastName = Console.ReadLine()!;
        Console.Write("Age: "); user.Age = int.Parse(Console.ReadLine()!);
        Console.Write("Gender M/F: "); user.Gender = Console.ReadLine()!.ToUpper() == "M";

        try
        {
            db.Users.Add(user);
            db.SaveChanges();
            Console.WriteLine("Istifadeci elave olundu");
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("Bele istifadeci uje var");
        }
    }

    static void SignIn(AppDbContext db)
    {
        Console.Write("UserName: "); string username = Console.ReadLine()!;
        Console.Write("Password: "); string password = Console.ReadLine()!;

        var user = db.Users.FirstOrDefault(u => u.UserName == username && u.Password == password);

        if (user != null)
            Console.WriteLine($" Giris oldu {user.FirstName} {user.LastName}");
        else
            Console.WriteLine("Bele istifadeci yoxdur");
    }
}