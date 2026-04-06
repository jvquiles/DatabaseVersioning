# EF Migrations guide

## Code first aproach

1. Install ef migration tool

```
dotnet tool install --global dotnet-ef
```

2. Install ef libraries to work with these tools

```
dotnet add .\DatabaseVersionWorker\DatabaseVersionWorker.csproj package Microsoft.EntityFrameworkCore.Design --version 8.0.25
```

3. Check for current migrations

```
dotnet ef migrations list --project .\DatabaseVersioning.Persistence\DatabaseVersioning.Persistence.csproj --startup-project .\DatabaseVersionWorker\DatabaseVersionWorker.csproj
```

4. Create a new migration

```
dotnet ef migrations add InitDB --project .\DatabaseVersioning.Persistence\DatabaseVersioning.Persistence.csproj --startup-project .\DatabaseVersionWorker\DatabaseVersionWorker.csproj --output-dir Models/Migrations
```

5. Delete last migration

```
dotnet ef migrations remove --project .\DatabaseVersioning.Persistence\DatabaseVersioning.Persistence.csproj --startup-project .\DatabaseVersionWorker\DatabaseVersionWorker.csproj
```

## Database first aproach

1. Create a `temporary database` copying the original well versioned database

2. Do you changes in the 'temporary database'
 
3. Create a disposable temporary Context and model in `Temp` folder (filling the connecitonstring parameter)

```
 dotnet ef dbcontext scaffold "Server=localhost,1433;Database=versioned-database;User Id=sa;Password=SuperSecurePassword123!;Encrypt=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --project .\DatabaseVersioning.Persistence\DatabaseVersioning.Persistence.csproj --startup-project .\DatabaseVersionWorker\DatabaseVersionWorker.csproj --output-dir Temp\Models --context-dir Temp --context TempContext
```

4. Copy all the modifications to the correct Context 

5. Remove the `Temp` folder and all its content from previous steps

5. Remove the `temporary database` database from previous steps

6. Create a new migration as explained in the 4th step of the `Code first aproach`