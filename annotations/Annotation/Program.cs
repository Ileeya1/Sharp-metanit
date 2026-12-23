var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

using (ApplicationContext db = new ApplicationContext())
{


    User user1 = new User { Name = "Alice", Email = "alice@example.com", PassportNumber = "123456", PassportSeries = "AB" };
    db.Users.Add(user1);
    db.SaveChanges();

    List<User> users = db.Users.ToList();

    foreach (User user in users)
    {
        Console.WriteLine($"Name: {user.Name}, Email: {user.Email}, Passport: {user.PassportSeries} {user.PassportNumber}");
    }
}

app.Run();
