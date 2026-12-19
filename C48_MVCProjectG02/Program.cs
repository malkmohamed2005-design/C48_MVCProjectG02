using C48_MVCProjectG02.Contexts;
using C48_MVCProjectG02.Repositories.Classes;
using C48_MVCProjectG02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace C48_MVCProjectG02;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllersWithViews();
        builder.Services.AddDbContext<GymDbContext>(options =>
        {
            if (builder.Configuration["Provider"] == "SQLite")
                options.UseSqlite(builder.Configuration.GetConnectionString("SQLite"));
            else
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });
        builder.Services.AddScoped<IPlanRepository, PlanRepository>();
        builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();

        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            DemoData.Initialize(scope.ServiceProvider.GetRequiredService<GymDbContext>());
        }
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();
        app.MapControllerRoute(name: "default", pattern: "{controller=Plan}/{action=Index}/{id?}");
        app.Run();
    }
}
