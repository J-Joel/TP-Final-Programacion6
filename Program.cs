using TP_Final_Programacion6.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
builder.Services.AddTransient<AuthTokenHandler>();
builder.Services.AddHttpClient("ProtectedApiClient", client =>
{
    // Define la dirección base de tu API (modifica el puerto según tu API)
    client.BaseAddress = new Uri("https://localhost:7236/");
    client.Timeout = TimeSpan.FromSeconds(30);
}).AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication("Cookies").AddCookie("Cookies", options =>
{
    options.Cookie.Name = "Cookies";
    options.LoginPath = "/";
    options.AccessDeniedPath = "/";

    //EXPIRA EN 2 MIN
    options.ExpireTimeSpan = TimeSpan.FromMinutes(2);

    //Remover con cada request activa
    options.SlidingExpiration = true;

});

builder.Services.AddAuthorization(); // Agrega el servicio de autorización
builder.Services.AddHttpContextAccessor(); // "Facilita" el acceso a los datos de la cookies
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
app.UseSession(); // Permite a la aplicacion utilizar variables de sesiones

app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


//app.MapFallbackToController("Index", "Home");// Pagina not found

app.Run();
