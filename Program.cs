var builder = WebApplication.CreateBuilder(args);

// Add services to the Dependecy Injection container.

//Databas connection
builder.Services.AddDbContext<FreakyDbContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
