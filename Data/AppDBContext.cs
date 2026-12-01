using Microsoft.EntityFrameworkCore;
using SairBharari.Models.Entities;

namespace SairBharari.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Trek> Treks { get; set; } = null!;
        public DbSet<TrekUser> Users { get; set; } = null!;
        public DbSet<ContactUs> ContactUs { get; set; } = null!;
        public DbSet<Gallery> Galleries { get; set; } = null!;
        public DbSet<GalleryPage> GalleryPages { get; set; } = null!;
        public DbSet<AdminViewTracking> AdminViewTrackings { get; set; } = null!;
        public DbSet<TrailLeader> TrailLeaders { get; set; } = null!;
        public DbSet<BannerSlide> BannerSlides { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Trek
            modelBuilder.Entity<Trek>(entity =>
            {
                entity.ToTable("Trek");
                entity.HasKey(e => e.TrekId);
                entity.Property(e => e.TrekId).UseIdentityColumn();
                entity.Property(e => e.Title).HasMaxLength(500);
                entity.Property(e => e.Location).HasMaxLength(500);
                entity.Property(e => e.Description).HasColumnType("nvarchar(max)");
                entity.Property(e => e.FromDate).HasColumnType("date");
                entity.Property(e => e.ToDate).HasColumnType("date");
                entity.Property(e => e.ImagePath).HasMaxLength(200);

                var trekFeesConverter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<int, string>(
                    v => v.ToString(),
                    v => string.IsNullOrWhiteSpace(v) ? 0 : Convert.ToInt32(v)
                );

                // TrekFees is stored as nvarchar(200) in database, converted to/from int in C#
                entity.Property(e => e.TrekFees)
                      .HasColumnType("nvarchar(200)")
                      .HasConversion(trekFeesConverter);

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Slogan).HasMaxLength(500);
                entity.Property(e => e.TrekDetailImagePath).HasMaxLength(500);
                entity.Property(e => e.DetailDescription).HasColumnType("nvarchar(max)");
                entity.Property(e => e.Itinerary).HasColumnType("nvarchar(max)");
                entity.Property(e => e.InclusionsExclusions).HasColumnType("nvarchar(max)");
                entity.Property(e => e.PackingList).HasColumnType("nvarchar(max)");
                entity.Property(e => e.IsFeatured);
                entity.Property(e => e.IsPastEvent);

                entity.HasMany(e => e.Users)
                      .WithOne(u => u.Trek)
                      .HasForeignKey(u => u.TrekId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Users (TrekUser)
            modelBuilder.Entity<TrekUser>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.UserId).UseIdentityColumn();
                entity.Property(e => e.FullName).HasMaxLength(250).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(100).IsRequired(false);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.Address).HasMaxLength(250);
                entity.Property(e => e.Age);
                entity.Property(e => e.AdharPanNumber).HasMaxLength(50);
                entity.Property(e => e.AdditionalNote).HasMaxLength(1000);
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.LastAdminViewedUserId);
            });

            // Configure ContactUs
            modelBuilder.Entity<ContactUs>(entity =>
            {
                entity.ToTable("ContactUs");
                entity.HasKey(e => e.ContactId);
                entity.Property(e => e.ContactId).UseIdentityColumn();
                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.EmailAddress).HasMaxLength(150);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.Website).HasMaxLength(200);
                entity.Property(e => e.Query).HasColumnType("nvarchar(max)");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            // Configure Gallery
            modelBuilder.Entity<Gallery>(entity =>
            {
                entity.ToTable("Gallery");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityColumn();
                entity.Property(e => e.ImagePath).HasMaxLength(500);
                entity.Property(e => e.Link).HasMaxLength(500);
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("GETDATE()");
            });

            // Configure GalleryPage
            modelBuilder.Entity<GalleryPage>(entity =>
            {
                entity.ToTable("GalleryPage");
                entity.HasKey(e => e.SeqNo);
                entity.Property(e => e.SeqNo).UseIdentityColumn();
                entity.Property(e => e.ImageUrl).HasMaxLength(255);
                entity.Property(e => e.Caption).HasMaxLength(255).IsRequired();
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("GETDATE()").IsRequired();
            });

            // Configure AdminViewTracking
            modelBuilder.Entity<AdminViewTracking>(entity =>
            {
                entity.ToTable("AdminViewTracking");
                entity.HasKey(e => e.AdminId);
                entity.Property(e => e.AdminId).HasMaxLength(50).IsRequired();
                entity.Property(e => e.LastViewedUserId).IsRequired();
                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("GETDATE()").IsRequired();
            });

            // Configure TrailLeader
            modelBuilder.Entity<TrailLeader>(entity =>
            {
                entity.ToTable("TrailLeaders");
                entity.HasKey(e => e.LeaderId);
                entity.Property(e => e.LeaderId).UseIdentityColumn();
                entity.Property(e => e.FullName).HasMaxLength(150).IsRequired();
                entity.Property(e => e.Role).HasMaxLength(150).IsRequired();
                entity.Property(e => e.Bio).HasColumnType("nvarchar(max)");
                entity.Property(e => e.ImagePath).HasMaxLength(500);
                entity.Property(e => e.DisplayOrder).HasDefaultValue(0);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("GETDATE()").IsRequired();
            });

            // Configure BannerSlide
            modelBuilder.Entity<BannerSlide>(entity =>
            {
                entity.ToTable("BannerSlides");
                entity.HasKey(e => e.SlideId);
                entity.Property(e => e.SlideId).UseIdentityColumn();
                entity.Property(e => e.PrimaryHeading).HasMaxLength(150).IsRequired();
                entity.Property(e => e.HighlightedHeading).HasMaxLength(150);
                entity.Property(e => e.Subheading).HasMaxLength(250);
                entity.Property(e => e.DisplayOrder).HasDefaultValue(1);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("GETDATE()").IsRequired();
            });
        }
    }
}
