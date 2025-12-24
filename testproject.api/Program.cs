using testproject.api.Data;
using testproject.api.Repository;
using testproject.api.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionstring = builder.Configuration.GetConnectionString("defaultConnection");
builder.Services.AddControllers();
builder.Services.AddScoped<AppDbContext>();
builder.Services.AddSqlServer<AppDbContext>(connectionstring);
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

    app.UseSwagger();
    app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
