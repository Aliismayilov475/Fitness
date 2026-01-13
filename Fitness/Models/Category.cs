using Fitness.Models;
using Fitness.Models.Common;




public class Category : BaseEntity
{
    public string Name { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = [];
}