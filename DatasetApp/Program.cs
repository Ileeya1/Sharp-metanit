var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

using (ApplicationContext db = new ApplicationContext())
{
    List<User> users = db.Users.ToList();
    List<Company> companies = db.Companies.ToList();

    foreach (var user in users)
    {
        Console.WriteLine($"User: {user.Name}, Company: {user.Company?.Name}");
    }

    foreach (var company in companies)
    {
        Console.WriteLine($"Company: {company.Name}, Users: {string.Join(", ", company.Users.Select(u => u.Name))}");
    }
}



app.Run();
