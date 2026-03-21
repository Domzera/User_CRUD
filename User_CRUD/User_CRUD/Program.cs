using User_CRUD.Data;
using Microsoft.EntityFrameworkCore;
using User_CRUD.Interface;
using User_CRUD.Repository;
using User_CRUD.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddDbContext<UserDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseHttpsRedirection();


BeginEndpoint.Map(app);
UserEndpoints.Map(app);

app.Run();
