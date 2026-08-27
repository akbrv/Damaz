using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Damaz.Models;
using Damaz.Services; // IAuthService, IListingService və IFavoriteService-in olduğu qovluq
using Serilog; // Serilog üçün
using Microsoft.AspNetCore.RateLimiting; // Rate Limiting üçün
using System.Threading.RateLimiting; // Rate Limiting üçün
using Damaz.Middlewares; // GlobalExceptionHandler-in olduğu qovluq (yoxdursa, öz qovluq adına uyğunlaşdır)

// 1. Serilog Konfiqurasiyası (Tətbiq başlamazdan əvvəl qurulur)
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Serilog-u tətbiqə əlavə edirik ki, standart loglama sistemini əvəz etsin
builder.Host.UseSerilog();

// DbContext Servisini Əlavə Edirik
builder.Services.AddDbContext<HeyvanAlqiSatqisiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. JWT Konfiqurasiyasının oxunması
var jwtSettings = builder.Configuration.GetSection("JwtSettings");

// 3. Authentication və JWT Bearer əlavə edilməsi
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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!)),
        ClockSkew = TimeSpan.Zero // Tokenin vaxtı bitən kimi dərhal ləğv edilməsi üçün
    };
});

// 4. Rate Limiting Konfiqurasiyası (DDoS və Brute-Force qorunması üçün)
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("FixedWindowPolicy", opt =>
    {
        opt.Window = TimeSpan.FromSeconds(10); // 10 saniyəlik vaxt pəncərəsi
        opt.PermitLimit = 30; // 10 saniyə ərzində maksimum 30 sorğu
        opt.QueueLimit = 2;   // Limit dolduqda 2 sorğu növbədə gözləyə bilər
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsync("Həddindən artıq sorğu göndərdiniz. Bir az sonra yenidən cəhd edin.", token);
    };
});

// 5. Global Exception Handler və Problem Details qeydiyyatı
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// 6. DI (Dependency Injection) Qeydiyyatı
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IListingService, ListingService>();
builder.Services.AddScoped<IFavoriteService, FavoriteService>();
builder.Services.AddControllers();

// AutoMapper-i sistemə tanıtmaq
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<Damaz.Mappings.MappingProfile>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==========================================
// YENİ ƏLAVƏ: CORS KONFİQURASİYASI
// ==========================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin() // Hər hansı bir frontend portuna icazə verir (məs: Live Server)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// 7. Middleware-lərin əlavə edilməsi (SIRA ÇOX ÖNƏMLİDİR!)
// Ən birinci xəta tutucunu işə salırıq ki, aşağıdakı proseslərdə xəta olsa dərhal yaxalasın
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// ==========================================
// YENİ ƏLAVƏ: CORS İŞƏ SALINMASI
// ==========================================
app.UseCors("AllowAll");
// Qeyd: UseCors mütləq UseRouting (əgər varsa), UseRateLimiter və UseAuthentication-dan əvvəl gəlməlidir.

// Rate Limiting-i Authentication-dan dərhal əvvəl işə salırıq
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers()
   .RequireRateLimiting("FixedWindowPolicy"); // Yaratdığımız Rate Limiting siyasətini Controller-lərə tətbiq edirik

app.Run();