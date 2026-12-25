public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public virtual List<Company> Companies { get; set; } = new List<Company>();
}