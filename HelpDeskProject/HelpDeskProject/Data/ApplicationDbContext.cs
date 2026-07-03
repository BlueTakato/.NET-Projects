using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using HelpDeskProject.Models;

namespace HelpDeskProject.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        //This property represents the Tickets table in the database
        public DbSet<Ticket> Tickets { get; set; } = null!;
    }
}
