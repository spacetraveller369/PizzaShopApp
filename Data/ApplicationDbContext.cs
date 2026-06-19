using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PizzaShopApp.Models; // Убедись, что юзинг на месте

namespace PizzaShopApp.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<AdBlock> AdBlocks { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }
}
