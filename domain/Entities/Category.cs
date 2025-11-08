namespace domain.Entities;

public class Category
{
    // ignore the warning must use init
    public int Id { get; set; }
    public string? Name { get; set; }
    
    public ICollection<Product>? Products { get; set; }
}