using Microsoft.EntityFrameworkCore;
using HorseWebsite1.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. إضافة اتصال قاعدة البيانات
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. إضافة دعم الـ Controllers والـ Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. إعدادات البيئة (التطوير أو الإنتاج)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // للسماح باستخدام الصور وملفات الـ CSS

app.UseRouting();

app.UseAuthorization();

// 4. تحديد صفحة البداية (Login)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();