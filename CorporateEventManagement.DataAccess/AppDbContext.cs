using Microsoft.EntityFrameworkCore;
using CorporateEventManagement.Entities;
using Task = CorporateEventManagement.Entities.Task;

namespace CorporateEventManagement.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // C# standartlarına uygun büyük harfli DbSet tanımlamalarımız
        public DbSet<Department> Departments { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Task> Tasks { get; set; }
        public DbSet<Expense> Expenses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fluent API: C# sınıflarını PostgreSQL'deki KÜÇÜK HARFLİ gerçek tablolarla eşleştiriyoruz
            modelBuilder.Entity<Department>().ToTable("departments");
            modelBuilder.Entity<Role>().ToTable("roles");
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Event>().ToTable("events");
            modelBuilder.Entity<Task>().ToTable("tasks");
            modelBuilder.Entity<Expense>().ToTable("expenses");

            // User Kolon Eşleştirmeleri (Senin gerçek tablonla birebir eşleşen hali)
            modelBuilder.Entity<User>(entity => 
            {
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.UserName).HasColumnName("user_name");
                entity.Property(e => e.UserEmail).HasColumnName("user_email");
                entity.Property(e => e.UserStatus).HasColumnName("user_status");
                entity.Property(e => e.DepartmentId).HasColumnName("department_id");
                entity.Property(e => e.RoleId).HasColumnName("role_id");
            });

            // Role Kolon Eşleştirmeleri
            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(e => e.RoleId).HasColumnName("role_id");
                entity.Property(e => e.RoleName).HasColumnName("role_name");
            });

            // Event Kolon Eşleştirmeleri
            modelBuilder.Entity<Event>(entity =>
            {
                entity.Property(e => e.EventId).HasColumnName("event_id");
                entity.Property(e => e.EventName).HasColumnName("event_name");
                entity.Property(e => e.Budget).HasColumnName("budget");
                entity.Property(e => e.StartDate).HasColumnName("start_date");
                entity.Property(e => e.EndDate).HasColumnName("end_date");
                entity.Property(e => e.EventStatus).HasColumnName("event_status");
            });

            // Task tablosu eşleştirmesi (Daha önce fully qualified yazdığımız kısım)
            modelBuilder.Entity<CorporateEventManagement.Entities.Task>(entity =>
            {
                entity.ToTable("tasks"); // Tablo ismi küçük harfli
                entity.Property(e => e.TaskId).HasColumnName("task_id");
                entity.Property(e => e.Title).HasColumnName("title");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.Deadline).HasColumnName("deadline");
                entity.Property(e => e.TaskStatus).HasColumnName("task_status");
                entity.Property(e => e.Priority).HasColumnName("priority");
                entity.Property(e => e.EventId).HasColumnName("event_id");

                entity.HasMany(t => t.Users)
                    .WithMany(u => u.Tasks)
                    .UsingEntity<Dictionary<string, object>>(
                        "task_assignments", // Köprü tablo ismi küçük harfli
                        j => j.HasOne<User>().WithMany().HasForeignKey("user_id").OnDelete(DeleteBehavior.Cascade),
                        j => j.HasOne<CorporateEventManagement.Entities.Task>().WithMany().HasForeignKey("task_id").OnDelete(DeleteBehavior.Cascade)
                    );
            });

            // 💡 YENİ EKLEYECEĞİMİZ KISIM: Department Kolon Eşleştirmeleri
            modelBuilder.Entity<Department>(entity =>
            {
                entity.Property(e => e.DepartmentId).HasColumnName("department_id");
                entity.Property(e => e.DepartmentName).HasColumnName("department_name");
            });

            // Çoka Çok (Many-to-Many) Köprü Tablo Eşleştirmesi: 
            // Task ve User arasındaki ilişkiyi 'task_assignments' isimli küçük harfli tabloya bağlıyoruz
            modelBuilder.Entity<Task>()
                .HasMany(t => t.Users)
                .WithMany(u => u.Tasks)
                .UsingEntity(j => j.ToTable("task_assignments")); 
        }
    }
}