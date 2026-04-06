using DatabaseVersioning.Persistence;
using DatabaseVersionWorker;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<DatabaseContext>(options => 
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("database"));
});
builder.Services.AddHostedService<DatabaseWorker>();

var host = builder.Build();
host.Run();