using Microsoft.EntityFrameworkCore;
using Manufacturing.Data.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Cookies;  // Add this for cookie authentication
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.



// Register controllers with views (MVC)
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();

// Add DbContext for your application
builder.Services.AddDbContext<ManufacturingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(options =>
{
    // MVC uses Cookies
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.Cookie.Name = "ManufacturingAuthCookie";
    options.Cookie.HttpOnly = true;
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
})
// JWT only for API, not for MVC
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "ManufacturingAPI",
        ValidAudience = "ManufacturingWeb",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("pL9!sD2#kAeF7@qWmZxT3^uV6nRbJ8cQyP4%gH1zK8!tB6"))
    };
});

// Add scoped services for token generation (if needed)
builder.Services.AddScoped<ITokenService, TokenService>();

// Register Swagger/OpenAPI for API documentation (optional)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Use authentication and authorization middleware
app.UseAuthentication();  // Important: Enables authentication (including both JWT and cookies)
app.UseAuthorization();   // Enables authorization

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");


//app.MapControllers();

app.Run();
