using Microsoft.EntityFrameworkCore;
using EfeAyas_Sinav.Models;

namespace EfeAyas_Sinav {
    public class KampusContext : DbContext {
        public KampusContext(DbContextOptions<KampusContext> options) : base(options) { }
        public DbSet<Etkinlik> Etkinlikler { get; set; }
    }
}
