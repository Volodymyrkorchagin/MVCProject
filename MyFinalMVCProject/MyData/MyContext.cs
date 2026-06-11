using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyFinalMVCProject.Models;

namespace MyFinalMVCProject.MyData
{
    public class MyContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public DbSet<Stationery> Stationeries { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<UsersContact> UsersContact { get; set; }

        public MyContext(DbContextOptions<MyContext> options) : base(options) { }
    }
}