using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);


WebApplication app = builder.Build();           

using (ApplicationContext db = new ApplicationContext())
{
    await db.Database.EnsureDeletedAsync();  
    await db.Database.EnsureCreatedAsync();
    Country country = new Country { Name = "USA" }; 
    Company company = new Company { Name = "Microsoft", Country = country };
    Company company2 = new Company { Name = "Apple", Country = country };
    User user = new User { Name = "John Doe", Company = company };
    User user2 = new User { Name = "Jane Smith", Company = company2 };
    User user1 = new User { Name = "Bob Doe", Company = company };

    db.Countries.Add(country);
    db.Companies.Add(company);
    db.Users.AddRange(user, user1, user2);

    await db.SaveChangesAsync();
}

using (ApplicationContext db = new ApplicationContext())
{
    var users = await db.Users.ToListAsync();
    foreach (var user in users)
    {
        Console.WriteLine($"User: {user.Name}, Company: {user.Company?.Name}, Country: {user.Company?.Country?.Name}");
    }
}

app.Run();