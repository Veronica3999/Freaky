using Freaky.Dto;
using Microsoft.EntityFrameworkCore;

namespace Freaky.Data
{
    public class FreakyDbContext : DbContext
    {
        public FreakyDbContext(DbContextOptions<FreakyDbContext> options) : base(options){ }

        public DbSet<ProductsDto> Products => Set<ProductsDto>();
    }
}
