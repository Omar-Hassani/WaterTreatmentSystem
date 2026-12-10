using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WaterTreatmentSystem.Models;

namespace WaterTreatmentSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Plant> Plants => Set<Plant>();
        public DbSet<WaterQualityAnalysis> WaterQualityAnalyses => Set<WaterQualityAnalysis>();
        public DbSet<PlantComponent> PlantComponents => Set<PlantComponent>();
        public DbSet<MaintenanceLog> MaintenanceLogs => Set<MaintenanceLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WaterQualityAnalysis>(e =>
            {
                e.HasOne(q => q.Plant)
                 .WithMany(p => p.QualityAnalyses)
                 .HasForeignKey(q => q.PlantId)
                 .OnDelete(DeleteBehavior.Cascade);

                // يسرّع جلب آخر تحليل لكل محطة
                e.HasIndex(q => new { q.PlantId, q.AnalysisDate });
            });

            modelBuilder.Entity<PlantComponent>()
                .HasOne(c => c.Plant)
                .WithMany(p => p.Components)
                .HasForeignKey(c => c.PlantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MaintenanceLog>(e =>
            {
                e.HasOne(m => m.Plant)
                 .WithMany(p => p.MaintenanceLogs)
                 .HasForeignKey(m => m.PlantId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(m => new { m.PlantId, m.MaintenanceDate });
            });
        }
    }
}
