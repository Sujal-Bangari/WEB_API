using EmployeeService.Repository;
using EmployeeService.Database;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddTransient<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddDbContext<EmployeeDbContext>(d=>d.UseSqlServer(builder.Configuration.GetConnectionString("MyConn")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();  //Swagger is a light-weight UI which gives data as a browser
}

app.UseHttpsRedirection();

app.MapControllers();  //core web api
app.Run();

