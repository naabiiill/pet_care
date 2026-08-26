using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.StaticFiles;
using PetCareAPI.Data;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// CORS — allow the HTML frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// MySQL via EF Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString!));

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// Configure static file provider for the HTML frontend
builder.Services.Configure<StaticFileOptions>(options =>
{
    options.FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        @"C:\Users\Nabil\OneDrive\Desktop\pet_care");
    options.RequestPath = "/petcare";
    options.ServeUnknownFileTypes = true;
    options.DefaultContentType = "text/html";
});

var app = builder.Build();

// Ensure DB is created and seeded
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Serve HTML frontend
app.MapGet("/", async context =>
{
    await context.Response.SendFileAsync(@"C:\Users\Nabil\OneDrive\Desktop\pet_care\index.html");
});
app.MapGet("/owners.html", async context =>
    await context.Response.SendFileAsync(@"C:\Users\Nabil\OneDrive\Desktop\pet_care\owners.html"));
app.MapGet("/pets.html", async context =>
    await context.Response.SendFileAsync(@"C:\Users\Nabil\OneDrive\Desktop\pet_care\pets.html"));
app.MapGet("/medical.html", async context =>
    await context.Response.SendFileAsync(@"C:\Users\Nabil\OneDrive\Desktop\pet_care\medical.html"));
app.MapGet("/vaccinations.html", async context =>
    await context.Response.SendFileAsync(@"C:\Users\Nabil\OneDrive\Desktop\pet_care\vaccinations.html"));
app.MapGet("/appointments.html", async context =>
    await context.Response.SendFileAsync(@"C:\Users\Nabil\OneDrive\Desktop\pet_care\appointments.html"));
app.MapGet("/billing.html", async context =>
    await context.Response.SendFileAsync(@"C:\Users\Nabil\OneDrive\Desktop\pet_care\billing.html"));
app.MapGet("/users.html", async context =>
    await context.Response.SendFileAsync(@"C:\Users\Nabil\OneDrive\Desktop\pet_care\users.html"));

app.Run();
