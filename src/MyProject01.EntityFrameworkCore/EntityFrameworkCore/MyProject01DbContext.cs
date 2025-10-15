using Abp.Zero.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyProject01.Authorization.Roles;
using MyProject01.Authorization.Users;
using MyProject01.Books;
using MyProject01.MultiTenancy;

public class MyProject01DbContext : AbpZeroDbContext<Tenant, Role, User, MyProject01DbContext>
{
    public DbSet<Book> Books { get; set; }

    public MyProject01DbContext(DbContextOptions<MyProject01DbContext> options)
        : base(options)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(b =>
        {
            b.Property(x => x.Title).IsRequired().HasMaxLength(256);
            b.Property(x => x.Author).IsRequired().HasMaxLength(128);
            b.Property(x => x.Price).HasColumnType("decimal(18,2)");
        });
    }
}
