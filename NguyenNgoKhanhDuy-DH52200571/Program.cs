using Microsoft.EntityFrameworkCore;
using NguyenNgoKhanhDuy_DH52200571.Data;
using NguyenNgoKhanhDuy_DH52200571.Services;

var builder = WebApplication.CreateBuilder(args);

// Chạy trong Docker (chỉ HTTP) thì đặt KhongDungHttps=true; mặc định vẫn bắt buộc HTTPS
var khongDungHttps = builder.Configuration.GetValue<bool>("KhongDungHttps");

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<BongRoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);          // NFR-04: hết phiên khi không hoạt động
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = khongDungHttps ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});

var app = builder.Build();

// Tạo CSDL theo migration và nạp dữ liệu giả lập (chỉ nạp khi CSDL còn trống)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BongRoContext>();
    // SQL Server trong Docker khởi động chậm hơn ứng dụng: thử lại tối đa 15 lần, mỗi lần cách 4 giây
    for (var lan = 1; ; lan++)
    {
        try { db.Database.Migrate(); break; }
        catch when (lan < 15) { Thread.Sleep(4000); }
    }
    DuLieuMau.Nap(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (!khongDungHttps) app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=DangNhap}/{action=Login}/{id?}");

app.Run();
