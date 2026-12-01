using Microsoft.EntityFrameworkCore;
using SairBharari.BL;
using SairBharari.Data;
using SairBharari.DL;
using SairBharari.Models.Entities;
using SairBharari.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("TrekDB");
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
    });
});

builder.Services.AddScoped<TrekDL>();
builder.Services.AddScoped<TrekBL>();
builder.Services.AddScoped<AdminDL>();
builder.Services.AddScoped<AdminBL>();
builder.Services.AddSingleton<ISiteSettingsService, SiteSettingsService>();

builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Ensure database schema exists (for fresh databases like Azure SQL) and seed default BannerSlides
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();
        db.Database.ExecuteSqlRaw(@"
            IF OBJECT_ID('dbo.BannerSlides', 'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[BannerSlides](
                    [SlideId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [PrimaryHeading] NVARCHAR(150) NOT NULL,
                    [HighlightedHeading] NVARCHAR(150) NULL,
                    [Subheading] NVARCHAR(250) NULL,
                    [DisplayOrder] INT NOT NULL CONSTRAINT [DF_BannerSlides_DisplayOrder] DEFAULT (1),
                    [IsActive] BIT NOT NULL CONSTRAINT [DF_BannerSlides_IsActive] DEFAULT (1),
                    [CreatedOn] DATETIME NOT NULL CONSTRAINT [DF_BannerSlides_CreatedOn] DEFAULT (GETDATE())
                );
            END");

        if (!db.BannerSlides.Any())
        {
            db.BannerSlides.AddRange(
                new BannerSlide { PrimaryHeading = "सैर", HighlightedHeading = "भरारी", Subheading = "निसर्गाच्या सान्निध्यात", DisplayOrder = 1, IsActive = true },
                new BannerSlide { PrimaryHeading = "यत्र", HighlightedHeading = "साहसम्", Subheading = "तत्र जीवनम्", DisplayOrder = 2, IsActive = true },
                new BannerSlide { PrimaryHeading = "चल", HighlightedHeading = "शिखरं", Subheading = "स्पृशामः", DisplayOrder = 3, IsActive = true },
                new BannerSlide { PrimaryHeading = "यात्रया", HighlightedHeading = "अनुभवः,", Subheading = "अनुभवेन ज्ञानम्", DisplayOrder = 4, IsActive = true }
            );
            db.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Startup BannerSlides table check/seed failed. Verify the TrekDB connection string.");
    }
}

app.UseSession();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "home",
    pattern: "",
    defaults: new { controller = "Dashboard", action = "trek" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
