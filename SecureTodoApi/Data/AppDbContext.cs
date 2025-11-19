using Microsoft.EntityFrameworkCore;
using SecureTodoApi.Models;

namespace SecureTodoApi.Data
{
    public class AppDbContext : DbContext
    {
        // <AppDbContext> ekledik
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        // { get; set; } ekledik (Artık Property oldular)
        public DbSet<User> Users { get; set; }
        public DbSet<TodoItem> Todos { get; set; }
    }
}