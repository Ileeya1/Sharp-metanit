public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public virtual Company? Company { get; set; }
}