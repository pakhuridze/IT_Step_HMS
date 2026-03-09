using HMS.API.Middleware;
using HMS.Application.Interfaces;
using HMS.Application.Services;
using HMS.Infrastructure.Data;
using HMS.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- 1. ბაზასთან კავშირის (DbContext) რეგისტრაცია ---
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- 2. Identity-ის კონფიგურაცია ---
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // პაროლის წესები დავალების სიმარტივისთვის
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// --- 3. JWT ავთენტიფიკაციის რეგისტრაცია ---
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(secretKey)
    };
});

// --- 4. სერვისების და ბიბლიოთეკების რეგისტრაცია (DI) ---
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Generic Repository
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Application Services
builder.Services.AddScoped<IHotelService, HotelService>();
builder.Services.AddScoped<IRoomService, RoomService>(); // <-- ეს დაამატე
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IIManagerService, ManagerService>();
builder.Services.AddScoped<IGuestService, GuestService>();
builder.Services.AddScoped<IReservationService, ReservationService>();

// API კონტროლერები
builder.Services.AddControllers();

// OpenAPI/Swagger
builder.Services.AddOpenApi();

var app = builder.Build();

// --- 5. Middleware Pipeline (თანმიმდევრობა მნიშვნელოვანია!) ---

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// გლობალური ერორების დამჭერი (უნდა იყოს რაც შეიძლება ზემოთ)
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

// ავთენტიფიკაცია და ავტორიზაცია
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// --- 6. Database Seeding (ავტომატური როლები და ადმინი) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await DbInitializer.SeedRolesAndAdminAsync(services);
        Console.WriteLine("--> Database Seeding completed successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"--> Error during Seeding: {ex.Message}");
    }
}

app.Run();