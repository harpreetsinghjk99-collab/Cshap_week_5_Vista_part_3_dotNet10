# Vista Case Study — Part 3

Completed .NET 10 reference for the **MVC Application** worksheet. `Vista.sln` contains the Part 2 trainer API (`Vista.Api`) and the new workshops MVC app (`Vista.Web`). Part 3 uses the MVC app to manage staff, workshops and workshop attendance. [Part 2 source](https://github.com/harpreetsinghjk99-collab/Csharp_Week4_Vista_Case_Study_Part_2_WebAPI_dotNet10)

## Run Part 3

Install the .NET 10 SDK and, for Visual Studio 2026, the ASP.NET and web development workload. Open `Vista.sln` and set **Vista.Web** as the startup project. Run the following in Package Manager Console to apply the included `InitialCreate` migration.

```powershell
Update-Database -Context WorkshopsContext -Project Vista.Web -StartupProject Vista.Web
```

For the .NET CLI, run these commands from the solution folder. Trust the HTTPS development certificate if prompted.

```sh
dotnet tool restore
dotnet build Vista.sln
dotnet ef database update --context WorkshopsContext --project Vista.Web --startup-project Vista.Web
dotnet dev-certs https --trust
dotnet run --project Vista.Web --launch-profile https
```

Open `https://localhost:7191` and append the routes below, as in the worksheet. `WorkshopsContext.DbPath` points to the workshops SQLite database. The migration seeds five staff, three workshops and six bookings.

## Find the worksheet code

| Worksheet section | Files or routes to explore |
| --- | --- |
| Workshops model and migration | `Vista.Web/Data/Staff.cs`, `Workshop.cs`, `WorkshopStaff.cs`, `WorkshopsContext.cs` and `Data/Migrations` |
| Staff CRUD | `StaffController` and `Views/Staff` at `/Staff` |
| Workshop CRUD | `WorkshopsController` and `Views/Workshops` at `/Workshops` |
| Staff bookings | `WorkshopStaffController` and `Views/WorkshopStaff` at `/WorkshopStaff` |
| Compound-key deletion | The **Delete** link and confirmation form carry both `WorkshopId` and `StaffId` |
| Filtered Staff List | The **Staff List** link on `/Workshops` opens `/WorkshopStaff/Index/{id}` |

To try the worksheet's booking, select **Word (Beginner)** and **Shripati** on `/WorkshopStaff/Create`. Use the resulting row's **Delete** link to remove that assignment. Workshop 1's **Staff List** should display its two seeded bookings.

The project uses the worksheet's EF Core and scaffolding versions. Patched NuGet dependencies are pinned so advisory warnings from the scaffolding package do not interrupt Package Manager Console.

Part 4 starts from this solution and adds the category picker and layout changes. [Part 4 reference](https://github.com/harpreetsinghjk99-collab/Cshap_week_5_Vista_part_4_dotNet10)
