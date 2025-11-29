using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ShoppingListBackend.Models;

public partial class ShoplistDbContext : DbContext
{
    public ShoplistDbContext()
    {
    }

    public ShoplistDbContext(DbContextOptions<ShoplistDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Shoplist> Shoplist { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        //=> optionsBuilder.UseSqlServer("Data Source=Aleksandr\\SQLEXALIAKSANDRR; Database=ShoplistDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        => optionsBuilder.UseSqlServer("Server=tcp:srvtilausdbar.database.windows.net,1433;Initial Catalog = ShoplistDB; Persist Security Info=False;User ID = CareeriaAdmin; Password=Careeria2025! ; MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout = 30;");

protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Shoplist>(entity =>
        {
            entity.ToTable("Shoplist");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.Item)
                .HasMaxLength(50)
                .IsFixedLength()
                .HasColumnName("item");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
