using Microsoft.EntityFrameworkCore;
using BRBelektro.Models;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;

namespace BRBelektro.Data
{
    public class AppDbContext : DbContext, IDataProtectionKeyContext
    {
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!;
        public DbSet<Inquiry> Inquiries { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }
}