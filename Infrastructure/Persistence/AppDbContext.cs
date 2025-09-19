using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Message> Messages { get; set; }
        public DbSet<ChatUser> ChatUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Message>(b =>
            {
                b.HasKey(m => m.Id);
                b.Property(m => m.SenderName).HasMaxLength(100);
                b.OwnsOne(typeof(MessageContent), "Content", cfg =>
                {
                    cfg.Property<string>("Text").HasColumnName("Content");
                });
                b.Property(m => m.SentAt).HasColumnType("TEXT");
                b.HasIndex("SentAt");
            });

            modelBuilder.Entity<ChatUser>(b =>
            {
                b.HasKey(u => u.Id);
                b.Property(u => u.Name).IsRequired().HasMaxLength(100);
            });
        }
    }
}
