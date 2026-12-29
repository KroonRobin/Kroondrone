using KroonDrone.Web.Data;
using KroonDrone.Web.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.MicrosoftAccount;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);


// Settings that only exist on the server, such as the login secret. This file is never in Git
Directory.SetCurrentDirectory(builder.Environment.ContentRootPath);
builder.Configuration.AddJsonFile("App_Data/settings.json", optional: true);

// Add services to the container.
builder.Services.AddRazorPages(o =>
    o.Conventions.AuthorizeFolder("/Admin", "Admin"));
builder.Services.AddRouting(o => o.LowercaseUrls = true);
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddSingleton<PostText>();
builder.Services.AddSingleton<PhotoStore>();

// Keep the keys of the login cookie in a fixed folder, so a restart logs nobody out
var keysFolder = builder.Configuration["Keys:Folder"];
if (!string.IsNullOrEmpty(keysFolder))
{
builder.Services.AddDataProtection()
    .SetApplicationName("KroonDrone")
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder));
}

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
    SeedData.AddServices(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Show our own page for errors without a page, such as 404
app.UseStatusCodePagesWithReExecute("/Error", "?code={0}");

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
