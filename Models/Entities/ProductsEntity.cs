namespace Freaky.Models.Entities
{
    public class ProductsEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public string Image { get; set; } = null!;
        public string Brand { get; set; } = null!;
        public string Sku { get; set; } = null!;
        
        public int Price { get; set; }
        public int CategoryId { get; set; }
        public CategoriesEntity Category { get; set; } = null!; //skapar relationen till categoriyid
        public DateTime PublishDate { get; set; }
        public DateTime Created_at { get; set; }
        public string Slug { get; set; } = null!;

    }
}
