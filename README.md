# Vista Case Study — Part 2

This is the completed .NET 10 reference for **Building the Trainer Web Service**. It starts from `Vista-Starter-02.zip` and follows the worksheet's controller and DTO examples. Open `Vista.sln` to work with the `Vista.Api` project.

## Run in Visual Studio 2026

1. Install the .NET 10 SDK and the ASP.NET and web development workload.
2. Set `Vista.Api` as the startup project and as the default project in Package Manager Console.
3. Check and apply the two migrations.

   ```powershell
   Get-Migration -Context TrainersDbContext -Project Vista.Api -StartupProject Vista.Api
   Update-Database -Context TrainersDbContext -Project Vista.Api -StartupProject Vista.Api
   ```

4. Start the `Vista.Api` profile and open [Swagger UI](https://localhost:7161/swagger/index.html). The launch profile serves Swagger in Development.

The initial migration from the starter is included. The second migration, `AlignTrainerModelNet10`, sets the 36 session dates to the worksheet's fixed 2023 values. The API uses `vista.trainers.api.net10.db` in the Documents location resolved by the runtime.

## Run with the .NET CLI

From the solution directory:

```sh
dotnet tool restore
dotnet build Vista.sln
dotnet ef database update --context TrainersDbContext --project Vista.Api
dotnet dev-certs https --trust
dotnet run --project Vista.Api --launch-profile Vista.Api
```

## Check the worksheet examples

| Exercise | Request | Expected result |
| --- | --- | --- |
| Trainers | `GET /api/Trainers` | Four seeded trainers on a fresh database. |
| Create a trainer | `POST /api/Trainers` with the worksheet's John Smith payload | `201 Created` with a generated ID. Follow the returned URL. |
| Categories | `GET /api/Categories` | A flat array ordered by code, with `categoryCode` and `categoryName`. |
| Trainer categories | `GET /api/TrainerCategories/1/ED` | `200 OK` with the two key values. |
| Assign a category | `POST /api/TrainerCategories` with `{"trainerId":1,"categoryCode":"LM"}` | `201 Created`. A duplicate gives `409`, an unknown trainer or category gives `400`, and `DELETE /api/TrainerCategories/1/LM` gives `204`. |
| Free sessions | `GET /api/Sessions/GetFreeSessions?date=2023-01-11&category=ED` | Sessions 2 and 12, with trainer names and no booking reference field. |
| Add availability | `POST /api/Sessions/AddSessionDate` with the worksheet's trainer 3 and `2023-02-01` payload | `201 Created`. Follow the returned URL to read the session. |
| Book | `PUT /api/Sessions/BookSession/3` with `{"sessionId":3,"sessionDate":"2023-01-12"}` | `200 OK` with booking details and a UUID. Repeating the request gives `400`. |
| Cancel | `PUT /api/Sessions/CancelSession?id=3&bookingReference=<returned UUID>` | `200 OK` with an empty response body. |

The project keeps the worksheet's package versions. It also pins patched versions of `Microsoft.OpenApi`, `NuGet.Packaging`, and `NuGet.Protocol` because the older transitive versions trigger NuGet advisory warnings that can stop Visual Studio's Package Manager Console.
