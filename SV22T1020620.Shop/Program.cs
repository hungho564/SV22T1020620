using Microsoft.AspNetCore.Authentication.Cookies;
using SV22T1020620.DataLayers.Interfaces;
using SV22T1020620.DataLayers.SQLServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//da them dung de dang nhap
builder.Services.AddSession();

string connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB");

builder.Services.AddScoped<ICustomerRepository>(sp =>
    new CustomerRepository(connectionString)); 

builder.Services.AddScoped<CustomerService>();

SV22T1020620.BusinessLayers.Configuration.Initialize(connectionString);


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
    });

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

//da them
app.UseSession();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
