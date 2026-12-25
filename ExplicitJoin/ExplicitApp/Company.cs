public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public virtual List<User> Users { get; set; } = new List<User>();
    public int CountryId { get; set; }
    public virtual Country? Country { get; set; }
}