using InstructorSystem.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Instructor/Login";
        options.AccessDeniedPath = "/Instructor/Login";
    });
builder.Services.AddAuthorization();
builder.Services.AddDbContext<InstructorDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("InstructorDatabase")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<InstructorDbContext>();
    database.Database.EnsureCreated();
    database.Database.ExecuteSqlRaw(
        "CREATE TABLE IF NOT EXISTS UserAccounts (" +
        "InstructorId TEXT NOT NULL PRIMARY KEY, " +
        "Email TEXT NOT NULL, " +
        "PasswordHash TEXT NOT NULL)");
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Instructor}/{action=Login}/{**id}")
    .WithStaticAssets();


app.Run();
