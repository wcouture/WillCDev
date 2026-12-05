using WillCDev.Components;
using WillCDev.Extensions;
using WillCDev.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Shared.Models.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSystemd();

// Add DbContext with MySQL
var mode = builder.Configuration.GetConnectionString("Mode") ?? string.Empty;
var connectionString = builder.Configuration.GetConnectionString(mode) 
    ?? throw new InvalidOperationException($"Connection string for mode: '{mode}' not found.");

builder.Services.AddDbContext<AuthDbContext>(options =>
{
    if (mode.Equals("mysql", StringComparison.OrdinalIgnoreCase))
        options.UseMySQL(connectionString);
    else if (mode.Equals("sqlite", StringComparison.OrdinalIgnoreCase))
        options.UseSqlite(connectionString);
});


builder.Services.AddHttpClient("Self", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseAddress"]!);
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        // Set your issuer, audience, and signing key here
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!))
    };
});

builder.Services.AddAuthorizationCore();
builder.Services.AddAuthorization();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllers();


// Add services
builder.Services.RegisterServicesFromAssembly(builder.Configuration);
// Load programs and commands
builder.Services.RegisterProgramsFromAssembly(builder.Configuration);
builder.Services.RegisterCommandsFromAssembly(builder.Configuration);

builder.Services.AddScoped(provider => (JwtAuthenticationStateProvider)provider.GetRequiredService<AuthenticationStateProvider>());

var app = builder.Build();

// Apply migrations and create database if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    bool databaseInitialized = false;
    int attemptCount = 0;
    while (!databaseInitialized)
    {
        try
        {
            var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
            db.Database.EnsureCreated();
            
            databaseInitialized = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while initializing the database: {ex.Message}");
            Console.WriteLine("Retrying database initialization in 1 second...");
            attemptCount++;
            if (attemptCount >= 5)
            {
                Environment.Exit(1);
                return;
            }
            // Optionally, add a delay before retrying
            Thread.Sleep(1000);
        }
    }

    if (databaseInitialized)
    {
        // Check if guest account exists and create it if necessary
        var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        if (!db.Users.Any(u => u.Username == "guest"))
        {
            Console.WriteLine("Creating guest account...");
            db.Users.Add(new User
            {
                Username = "guest",
                PasswordHash = "guest"
            });
            db.SaveChanges();
        }
    }

}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapControllers();

app.Run();
