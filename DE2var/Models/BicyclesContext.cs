using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DE2var.Models;

public partial class BicyclesContext : DbContext
{
    public BicyclesContext()
    {
    }

    public BicyclesContext(DbContextOptions<BicyclesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Auth> Auths { get; set; }
    public virtual DbSet<Category> Categories { get; set; }
    public virtual DbSet<Measurement> Measurements { get; set; }
    public virtual DbSet<Order> Orders { get; set; }
    public virtual DbSet<OrderContent> OrderContents { get; set; }
    public virtual DbSet<PickupPoint> PickupPoints { get; set; }
    public virtual DbSet<Producer> Producers { get; set; }
    public virtual DbSet<Product> Products { get; set; }
    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<Status> Statuses { get; set; }
    public virtual DbSet<Supplier> Suppliers { get; set; }
    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=10.137.203.94,1433;Database=DE2var;User Id=23.102-04;Password=Steshaho27;TrustServerCertificate=True;",
                sql => sql.EnableRetryOnFailure());
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auth>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("auth_id_pkey");
            entity.ToTable("auth");

            entity.Property(e => e.Id)
                .UseIdentityColumn()                    
                .HasColumnName("Id");
            entity.Property(e => e.Login)
                .HasMaxLength(255)                      
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("categories_pkey");
            entity.ToTable("categories");

            entity.HasIndex(e => e.Name, "categories_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Measurement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("measurements_pkey");
            entity.ToTable("measurements");

            entity.HasIndex(e => e.Name, "measurements_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orders_pkey");
            entity.ToTable("orders");

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.Code)
                .HasMaxLength(255)                      
                .HasColumnName("code");
            entity.Property(e => e.DateOfDelivery)
                .HasColumnType("date")                        
                .HasColumnName("date_of_delivery");
            entity.Property(e => e.DateOfOrdering)
                .HasColumnType("date")
                .HasColumnName("date_of_ordering");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(255)
                .HasColumnName("middle_name");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.PickupPointId).HasColumnName("pickup_point_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Surname)
                .HasMaxLength(255)
                .HasColumnName("surname");

            entity.HasOne(d => d.PickupPoint)
                .WithMany(p => p.Orders)
                .HasForeignKey(d => d.PickupPointId)
                .IsRequired()                           
                .OnDelete(DeleteBehavior.Restrict)      
                .HasConstraintName("orders_pickup_point_id_fkey");

            entity.HasOne(d => d.Status)
                .WithMany(p => p.Orders)
                .HasForeignKey(d => d.StatusId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("orders_status_id_fkey");
        });

        modelBuilder.Entity<OrderContent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("order_content_pkey");
            entity.ToTable("order_content");

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");

            entity.HasOne(d => d.Order)
                .WithMany(p => p.OrderContents)
                .HasForeignKey(d => d.OrderId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade)       
                .HasConstraintName("order_content_order_id_fkey");

            entity.HasOne(d => d.Product)
                .WithMany(p => p.OrderContents)
                .HasForeignKey(d => d.ProductId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("order_content_product_id_fkey");
        });

        modelBuilder.Entity<PickupPoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pickup_points_pkey");
            entity.ToTable("pickup_points");

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .HasColumnName("address");
            entity.Property(e => e.Index)
                .HasMaxLength(20)
                .HasColumnName("index");
        });

        modelBuilder.Entity<Producer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("producers_pkey");
            entity.ToTable("producers");

            entity.HasIndex(e => e.Name, "producers_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("products_pkey");
            entity.ToTable("products");

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.Article)
                .HasMaxLength(100)
                .HasColumnName("article");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Cost)
                .HasPrecision(18, 2)                    
                .HasColumnName("cost");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Discount).HasColumnName("discount");
            entity.Property(e => e.Image)
                .HasMaxLength(1000)
                .HasColumnName("image");
            entity.Property(e => e.MeasurementId).HasColumnName("measurement_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.ProducerId).HasColumnName("producer_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");

            entity.HasOne(d => d.Category)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("products_category_id_fkey");

            entity.HasOne(d => d.Measurement)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.MeasurementId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("products_measurement_id_fkey");

            entity.HasOne(d => d.Producer)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.ProducerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("products_producer_id_fkey");

            entity.HasOne(d => d.Supplier)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.SupplierId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("products_supplier_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");
            entity.ToTable("roles");

            entity.HasIndex(e => e.Name, "roles_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("statuses_pkey");
            entity.ToTable("statuses");

            entity.HasIndex(e => e.Name, "statuses_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("suppliers_pkey");
            entity.ToTable("suppliers");

            entity.HasIndex(e => e.Name, "suppliers_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");
            entity.ToTable("users");

            entity.Property(e => e.Id)
                .UseIdentityColumn()
                .HasColumnName("Id");
            entity.Property(e => e.AuthId).HasColumnName("auth_id");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(255)
                .HasColumnName("middle_name");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Surname)
                .HasMaxLength(255)
                .HasColumnName("surname");

            entity.HasOne(d => d.Auth)
                .WithMany(p => p.Users)
                .HasForeignKey(d => d.AuthId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict)      
                .HasConstraintName("users_auth_id_fkey");

            entity.HasOne(d => d.Role)
                .WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("users_role_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}