# MVC Session 03 | Route Gym

Open C48_MVCProjectG02.sln with the .NET 9 SDK installed. Restore NuGet packages on the first run.

## Run

- SQL Server profile (default) uses Windows authentication on the local default SQL Server instance. Adjust DefaultConnection in appsettings.json for another instance. Use a new database dedicated to this demo.
- SQLite profile runs without SQL Server. On Windows, double-click Run-SQLite.bat. From the solution folder on any OS, run `dotnet run --project C48_MVCProjectG02 --launch-profile SQLite`.
- Visit http://localhost:5118/Plan. Choose Edit on Monthly Plan, change 30 days to 33 and save. Refresh to confirm the update. Try a description shorter than five characters to see validation.

Each profile creates its own database with three plans on first use. The demo includes the Plan and Membership data needed by this session. An inactive plan or a plan with a membership ending in the future cannot be edited. The other sidebar modules and status buttons are outside the edit demo.

## Recording guide

| Part | Files |
| --- | --- |
| 01 | Part01-LINQ.cs.txt contains the standalone slide examples |
| 02 | Repositories/Interfaces and Repositories/Classes |
| 03 | Program.cs, appsettings.json, Contexts/GymDbContext.cs and constructors |
| 04 | Controllers/PlanController.cs, Edit GET and MembershipRepository.AnyAsync |
| 05 | ViewModels, Views/Plan, manual mapping in Index and Edit |
| 06 | Edit POST, PlanRepository.UpdateAsync, validation and TempData |

Based on the session recordings and the [provided frontend](https://github.com/ranahatem24/C48GYM-System-FrontRepo). The local seed, dedicated database name and SQLite launcher are setup additions.
