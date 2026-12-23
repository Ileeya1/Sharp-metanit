using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

[Index("Email", IsUnique = true, Name = "CustomIndex")]
[EntityTypeConfiguration(typeof(UserConfiguration))]
public class User
{
    [Key]
    public int Id { get; set; }
    public string? PassportSeries { get; set; }
    public string? PassportNumber { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    
}