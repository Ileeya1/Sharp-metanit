using System.ComponentModel.DataAnnotations.Schema;
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CompanyInfoId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public Company? Company { get; set; }
}