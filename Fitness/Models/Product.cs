using Fitness.Models.Common;

namespace Fitness.Models
{
    public class Product:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null;
    }

    public class Category : BaseEntity
    {
        public string Name { get; set; } = null;
        public ICollection<Product> Products { get; set; } = [];
    }
}
