////using Microsoft.AspNetCore.Identity;
////using Microsoft.EntityFrameworkCore;
////using Quiz.Data;
////using Quiz.Models;

////var builder = WebApplication.CreateBuilder(args);

////builder.Services.AddDbContext<QuizDbContext>(options =>
////    options.UseSqlServer(
////        builder.Configuration.GetConnectionString("DefaultConnection")
////    )
////);

////builder.Services
////    .AddIdentity<AppUser, IdentityRole>(options =>
////    {
////        options.Password.RequireDigit = false;
////        options.Password.RequireNonAlphanumeric = false;
////        options.Password.RequireUppercase = false;
////        options.Password.RequiredLength = 6;
////    })
////    .AddEntityFrameworkStores<QuizDbContext>()
////    .AddDefaultTokenProviders();


////builder.Services.ConfigureApplicationCookie(options =>
////{
////    options.Events.OnRedirectToLogin = context =>
////    {
////        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
////        return Task.CompletedTask;
////    };

////    options.Events.OnRedirectToAccessDenied = context =>
////    {
////        context.Response.StatusCode = StatusCodes.Status403Forbidden;
////        return Task.CompletedTask;
////    };
////});

////builder.Services.AddDistributedMemoryCache();

////builder.Services.AddSession(options =>
////{
////    options.IdleTimeout = TimeSpan.FromMinutes(15);
////    options.Cookie.HttpOnly = true;
////    options.Cookie.IsEssential = true;
////});

////builder.Services.AddControllers();
////builder.Services.AddEndpointsApiExplorer();
////builder.Services.AddSwaggerGen();

////var app = builder.Build();

////await DbSeeder.SeedAsync(app.Services);

////if (app.Environment.IsDevelopment())
////{
////    app.UseSwagger();
////    app.UseSwaggerUI();
////}

////app.UseHttpsRedirection();
////app.UseDefaultFiles();
////app.UseStaticFiles();

////app.UseRouting();

////app.UseSession();

////app.UseAuthentication();
////app.UseAuthorization();

////app.MapControllers();

////app.Run();

//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Quiz.Data;
//using Quiz.Models;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddDbContext<QuizDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddIdentity<AppUser, IdentityRole>()
//    .AddEntityFrameworkStores<QuizDbContext>()
//    .AddDefaultTokenProviders();

//builder.Services.AddAuthorization(options =>
//{
//    options.FallbackPolicy = new AuthorizationPolicyBuilder()
//        .RequireAuthenticatedUser()
//        .Build();
//});

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
//builder.Services.AddDistributedMemoryCache();
//builder.Services.AddSession();

//var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();
//app.UseRouting();
//app.UseSession();
//app.UseAuthentication();
//app.UseAuthorization();
//app.MapControllers();
//app.Run();


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Quiz.Data;
using Quiz.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<QuizDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<QuizDbContext>()
    .AddDefaultTokenProviders();

// ✅ JWT CONFIG
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// ✅ simple authorization
builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT token}"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
}); 
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.UseAuthentication(); 
app.UseAuthorization(); 

app.MapControllers();

app.Run();