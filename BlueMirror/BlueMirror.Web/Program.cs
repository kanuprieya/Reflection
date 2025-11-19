using BlueMirror.DAL.Repository;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Reflection.BLL.Services;
using Reflection.DAL;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<FavoriteRepository>();
builder.Services.AddScoped<FavoriteService>();
builder.Services.AddSession();  //for storing Spotify access token in session

// Register Spotify services
builder.Services.AddScoped<SpotifyAuthService>();
builder.Services.AddScoped<SpotifyService>();


// Logging setup
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    b => b.MigrationsAssembly("Reflection.DAL")));



builder.Logging.AddDebug();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
    });

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();  //for static files css,jss

app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();


// Routing configuration
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Register}/{id?}");

app.Run();
