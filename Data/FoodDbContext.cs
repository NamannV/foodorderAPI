using Microsoft.EntityFrameworkCore;
using FoodOrderAPI.Models;

namespace FoodOrderAPI.Data
{
    public class FoodDbContext : DbContext
    {
        public FoodDbContext(DbContextOptions<FoodDbContext> options)
            : base(options)
        {
        }

        public DbSet<Food> Foods { get; set; }

        public DbSet<Order> Orders { get; set; }
    }
}