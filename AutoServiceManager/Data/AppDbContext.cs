using AutoServiceManager.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceManager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Mechanic> Mechanics { get; set; }
        public DbSet<ServiceItem> Services { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderService> OrderServices { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Таблиця clients
            modelBuilder.Entity<Client>(entity =>
            {
                entity.ToTable("clients"); // Ім'я таблиці в PostgreSQL
                entity.HasKey(e => e.Id); // Первинний ключ
                entity.Property(e => e.Id).HasColumnName("id"); // Колонка id
                entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20).IsRequired();
                entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(100);
            });

            // Таблиця cars 
            modelBuilder.Entity<Car>(entity =>
            {
                entity.ToTable("cars");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ClientId).HasColumnName("client_id");
                entity.Property(e => e.VinCode).HasColumnName("vin_code").HasMaxLength(17).IsRequired();
                entity.Property(e => e.PlateNumber).HasColumnName("plate_number").HasMaxLength(15).IsRequired();
                entity.Property(e => e.Brand).HasColumnName("brand").HasMaxLength(50).IsRequired();
                entity.Property(e => e.Model).HasColumnName("model").HasMaxLength(50).IsRequired();
                entity.Property(e => e.Year).HasColumnName("year");

                // Зв'язок "багато до одного": багато авто (Cars) належать одному клієнту (Client)
                entity.HasOne(e => e.Client)
                      .WithMany(c => c.Cars)
                      .HasForeignKey(e => e.ClientId);
            });

            // --- Таблиця mechanics ---
            modelBuilder.Entity<Mechanic>(entity =>
            {
                entity.ToTable("mechanics");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Specialization).HasColumnName("specialization").HasMaxLength(50);
                entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20).IsRequired();
            });

            // --- Таблиця services ---
            modelBuilder.Entity<ServiceItem>(entity =>
            {
                entity.ToTable("services");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                // decimal(10,2) — точний грошовий тип у базі без проблем двійкової арифметики float/double
                entity.Property(e => e.Price).HasColumnName("price").HasColumnType("decimal(10,2)");
            });

            // --- Таблиця orders ---
            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("orders");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.CarId).HasColumnName("car_id");
                entity.Property(e => e.MechanicId).HasColumnName("mechanic_id");
                entity.Property(e => e.Mileage).HasColumnName("mileage");
                entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20);
                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("timestamp without time zone");

                // кожне замовлення прив'язане до авто...
                entity.HasOne(e => e.Car)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(e => e.CarId);

                // ...та до механіка (якщо призначений)
                entity.HasOne(e => e.Mechanic)
                      .WithMany(m => m.Orders)
                      .HasForeignKey(e => e.MechanicId);
            });

            // --- Таблиця order_services (зв'язок замовлень і послуг) ---
            modelBuilder.Entity<OrderService>(entity =>
            {
                entity.ToTable("order_services");
                // Складений первинний ключ з двох колонок: order_id + service_id
                entity.HasKey(e => new { e.OrderId, e.ServiceId });
                entity.Property(e => e.OrderId).HasColumnName("order_id");
                entity.Property(e => e.ServiceId).HasColumnName("service_id");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.ActualPrice).HasColumnName("actual_price").HasColumnType("decimal(10,2)");

                // Зв'язок позиції із замовленням
                entity.HasOne(e => e.Order)
                      .WithMany(o => o.OrderServices)
                      .HasForeignKey(e => e.OrderId);

                // Зв'язок позиції з довідником послуг
                entity.HasOne(e => e.Service)
                      .WithMany(s => s.OrderServices)
                      .HasForeignKey(e => e.ServiceId);
            });
        }

    }
}
