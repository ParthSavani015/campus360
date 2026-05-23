using Campus360.Classes;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddHttpContextAccessor();


// Add services to the container.
builder.Services.AddControllersWithViews();


// ✅ Add Session support
builder.Services.AddSession(options =>
{
  options.IdleTimeout = TimeSpan.FromMinutes(30); // Session expires in 30 min
  options.Cookie.HttpOnly = true; // Protects cookie from client-side scripts
  options.Cookie.IsEssential = true; // Needed for GDPR compliance
});

// ✅ SIGNALR (YOU MISSED THIS)
builder.Services.AddSignalR();

builder.Services.AddScoped<ClsChat>();
builder.Services.AddScoped<ClsCalendar>();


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

// ✅ Add session BEFORE authorization
app.UseSession();

app.UseAuthorization();

// ✅ SIGNALR HUB ROUTE (YOU MISSED THIS)
app.MapHub<Campus360.Hubs.ChatHub>("/chatHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=LoginBasic}/{id?}");

app.Run();
