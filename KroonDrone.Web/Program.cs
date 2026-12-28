using KroonDrone.Web.Data;
using KroonDrone.Web.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.MicrosoftAccount;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(o =>
    o.Conventions.AuthorizeFolder("/Admin", "Admin"));
builder.Services.AddRouting(o => o.LowercaseUrls = true);
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddSingleton<PostText>();
builder.Services.AddSingleton<PhotoStore>();

var auth = builder.Services.AddAuthentication(o =>
{
    o.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    o.DefaultChallengeScheme = MicrosoftAccountDefaults.AuthenticationScheme;
})
.AddCookie(o =>
{
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.AccessDeniedPath = "/geentoegang";
});

var clientId = builder.Configuration["Auth:Microsoft:ClientId"];
if (!string.IsNullOrEmpty(clientId))
{
    auth.AddMicrosoftAccount(o =>
    {
        o.ClientId = clientId;
        o.ClientSecret = builder.Configuration["Auth:Microsoft:ClientSecret"]!;
        o.AuthorizationEndpoint = "https://login.microsoftonline.com/consumers/oauth2/v2.0/authorize";
        o.TokenEndpoint = "https://login.microsoftonline.com/consumers/oauth2/v2.0/token";
        o.AdditionalAuthorizationParameters["prompt"] = "select_account";
        o.AccessDeniedPath = "/geentoegang";
    });
}
var admins = builder.Configuration.GetSection("Auth:Admins").Get<AdminAccount[]>() ?? [];

builder.Services.AddAuthorization(o =>
    o.AddPolicy("Admin", p => p.RequireAssertion(ctx =>
    {
        var email = ctx.User.FindFirstValue(ClaimTypes.Email);
        var id = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);

        return !string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(id)
            && admins.Any(a =>
                string.Equals(a.Email, email, StringComparison.OrdinalIgnoreCase)
                && a.NameIdentifier == id);
    })));

var app = builder.Build();

// Create or update the database when the site starts
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (app.Environment.IsDevelopment())
    {
        SeedData.AddExamplePosts(db);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Uploaded photos are outside wwwroot, so they need their own line
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(app.Services.GetRequiredService<PhotoStore>().Folder),
    RequestPath = "/uploads"
});

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
