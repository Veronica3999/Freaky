namespace Freaky.Models.Entities
{
    public class CategoriesEntity
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public required string CategoryName { get; set; }
        public required string CategoryImage { get; set; }
        public ICollection<ProductsEntity> Products { get; set; } = new List<ProductsEntity>();
    }
}
