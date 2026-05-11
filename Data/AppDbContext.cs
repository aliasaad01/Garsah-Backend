using Microsoft.EntityFrameworkCore;
using PlantCare.Models;

namespace PlantCare.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Plant> Plants { get; set; }
        public DbSet<UserPlant> UserPlants { get; set; }
        public DbSet<CareSchedule> CareSchedules { get; set; }
        public DbSet<TaskLog> TaskLogs { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<CareTip> CareTips { get; set; }

        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(p => p.Price)
                .HasPrecision(10, 2);


            //هون لازم قبل حذف اي شي نحذف الاشياء المرتبطة به اولا نتبه عال controller
            modelBuilder.Entity<Notification>(entity =>
            {
                // 1. فك العلاقة مع CareSchedules
                entity.HasOne(d => d.CareSchedule)
                    .WithMany(p => p.Notifications)
                    .HasForeignKey(d => d.CareScheduleId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 2. فك العلاقة مع UserPlants
                entity.HasOne(d => d.UserPlant)
                    .WithMany(p => p.Notifications)
                    .HasForeignKey(d => d.UserPlantId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 3. فك العلاقة مع Users
                entity.HasOne(d => d.User)
                    .WithMany(p => p.Notifications)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


        

        }

    }
}
