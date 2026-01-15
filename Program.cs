using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EduConnectOrigin.Data;
using EduConnectOrigin.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. إحضار نص الاتصال بقاعدة البيانات
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// 2. تسجيل الـ DbContext للتعامل مع قاعدة البيانات
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 3. إعداد نظام الـ Identity وتخصيص شروط الحماية
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.SignIn.RequireConfirmedAccount = false; // تعطيل تأكيد الإيميل لتسهيل التجربة حالياً
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 4. إعداد مسارات الروابط الافتراضية لنظام الهوية (مهم جداً لعمل الأزرار)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// 5. إضافة خدمات الـ MVC و Razor Pages
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// إعداد بيئة العمل
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 6. تفعيل نظام الصلاحيات والحماية (الترتيب هنا حرج جداً)
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// 7. معالجة طلب تسجيل الخروج يدوياً لضمان استجابة الزر فوراً
app.MapPost("/Identity/Account/Logout", async (SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    // Redirect("/") تضمن نقلك للصفحة الرئيسية (صفحة الزوار) فوراً بعد الخروج
    return Results.Redirect("/");
});

// 8. تعيين المسارات الافتراضية للتطبيق
app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();