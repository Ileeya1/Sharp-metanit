using (ApplicationContext db = new ApplicationContext())
{
    User user1 = new User { Name = "Tom"};
    User user2 = new User { Name = "Bob" };
    User user3 = new User { Name = "Sam"};
 
    Company company1 = new Company { Name = "Google", Users = { user1, user2} };
    Company company2 = new Company { Name = "Microsoft", Users = { user3 } };
 
    db.Companies.AddRange(company1, company2);  // добавление компаний
    db.Users.AddRange(user1, user2, user3);     // добавление пользователей
    db.SaveChanges();
 
    foreach (var user in db.Users.ToList())
    {
        Console.WriteLine($"{user.Name} работает в {user.Company?.Name}");
    }

    foreach (var company in db.Companies.ToList())
    {
        Console.WriteLine($"{company.Name} имеет {company.Users.Count} сотрудников");
    }
}