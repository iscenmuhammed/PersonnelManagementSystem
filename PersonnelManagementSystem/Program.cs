using Microsoft.EntityFrameworkCore;
using PersonnelManagementSystem.Data;
using PersonnelManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

//  Authentication Configuration (Cookie-based)
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";  // Giriş yolu
        options.LogoutPath = "/Account/Logout"; // Çıkış yolu
        options.AccessDeniedPath = "/Account/AccessDenied"; // Erişim reddedildi yolu.
    });

//  Authorization Configuration
builder.Services.AddAuthorization();

//  EF Core + Oracle DB Bağlantısı
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("OracleDb")));

//  MVC Desteği
builder.Services.AddControllersWithViews();

//  HTTP Client ve ReCaptcha Validator
builder.Services.AddHttpClient();
builder.Services.AddScoped<ReCaptchaValidator>();

var app = builder.Build();

//  Hata Yönetimi
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error"); // Hata durumunda yönlendirme
    app.UseHsts();  // HTTPS zorunluluğu
}

//  Middleware sırası
app.UseHttpsRedirection(); // HTTPS'e yönlendirme
app.UseStaticFiles();      // Statik dosyaların sunulması

app.UseRouting();          // Routing (Yönlendirme) işlemleri

app.UseAuthentication();   // Kullanıcı doğrulama
app.UseAuthorization();    // Yetkilendirme

//  Default Route (Giriş Ekranı)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");  // Login sayfasına yönlendirme

app.Run();


// Dapper(MicroORM), EntityFramework, NHibernate, Linq, Lambda, Microservice Architecture, MongoDB, Redis, RabbitMQ, Docker
