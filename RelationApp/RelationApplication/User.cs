public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;    
    public Company? Company { get; set; }
    public int? CompanyId { get; set; }
}