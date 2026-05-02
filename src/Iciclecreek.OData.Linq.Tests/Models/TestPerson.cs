namespace Iciclecreek.OData.Linq.Tests.Models;

public class TestPerson
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public decimal Salary { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? BirthDate { get; set; }
    public Guid Id { get; set; }
    public string? Email { get; set; }
}
