using C48_MVCProjectG02.Entities;

namespace C48_MVCProjectG02.Contexts;

internal static class DemoData
{
    public static void Initialize(GymDbContext db)
    {
        if (!db.Database.EnsureCreated()) return;

        db.Plans.AddRange(
            new Plan { Name = "Monthly Plan", Description = "Full gym access for 30 days",
                DurationDays = 30, Price = 500, IsActive = true },
            new Plan { Name = "Quarterly Plan", Description = "Full gym access for 90 days with group classes",
                DurationDays = 90, Price = 1350, IsActive = true },
            new Plan { Name = "Annual Plan", Description = "Full gym access for 365 days plus personal trainer assessment",
                DurationDays = 365, Price = 4500, IsActive = true });
        db.SaveChanges();
    }
}
