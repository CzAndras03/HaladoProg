using HaladoProgBeadando;
using HaladoProgBeadando.Repositories;
using HaladoProgBeadando.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "API",
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = System.IO.Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

builder.Services.AddMvc();
builder.Services.AddHttpClient();
builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddTransient<UserRepository>();
builder.Services.AddTransient<CourseRepository>();
builder.Services.AddTransient<SubjectRepository>();
builder.Services.AddTransient<CourseScheduleRepository>();
builder.Services.AddTransient<NotificationRepository>();
builder.Services.AddHostedService<NotificationBackgroundService>();

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

var seedLogger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseSeeder");
await DatabaseSeeder.SeedIfEmptyAsync(app.Services, seedLogger);

app.UseRouting();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
