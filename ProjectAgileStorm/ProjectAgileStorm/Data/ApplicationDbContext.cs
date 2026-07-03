using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjectAgileStorm.Models;

namespace ProjectAgileStorm.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }
        public DbSet<Vote> Votes { get; set; }

        //Para evitar el borrado en cascada, se puede configurar en OnModelCreating
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Configurar la relación entre Room y TaskItem para evitar el borrado en cascada
            builder.Entity<TaskItem>()
                .HasOne(t => t.Room)
                .WithMany(r => r.Tasks)
                .HasForeignKey(t => t.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
            // Configurar la relación entre TaskItem y Vote para evitar el borrado en cascada
            builder.Entity<Vote>()
                .HasOne(v => v.TaskItem)
                .WithMany(t => t.Votes)
                .HasForeignKey(v => v.TaskItemId)
                .OnDelete(DeleteBehavior.Restrict);

            /*builder.Entity<Vote>()
                .HasOne(v => v.TaskItem)
                .WithMany(t => t.Votes)
                .OnDelete(DeleteBehavior.Cascade);*/
        }
    }
}
