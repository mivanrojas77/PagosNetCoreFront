//var builder = WebApplication.CreateBuilder(args);
//// Add services to the container.
//builder.Services.AddRazorPages();
//var app = builder.Build();
//// Configure the HTTP request pipeline.
////if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}
//app.UseHttpsRedirection();
//app.UseStaticFiles();
//app.UseRouting();
//app.UseAuthorization();
//app.MapRazorPages();
//app.Run();

// Build the application
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var app = builder.Build();

//****************************************Lectura de estaticos*********************************************//
var configuration = builder.Configuration;
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Cadena = configuration.GetConnectionString("Pago");
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Url = configuration["AppSettings:008"].ToString();
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Host = configuration["AppSettings:002"].ToString();
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Port = configuration["AppSettings:003"].ToString();
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Usuario = configuration["AppSettings:004"].ToString();
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Password = configuration["AppSettings:005"].ToString();
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Ssl = configuration["AppSettings:006"].ToString();
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Arroba = configuration["AppSettings:018"].ToString();
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Partelink = configuration["AppSettings:007"].ToString();
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Msg01 = configuration["AppSettings:001"].ToString();
Praxair.Negocio.BackPagosEnLinea.Utilidades.Estatico.Msg00 = configuration["AppSettings:000"].ToString();
//*********************************************************************************************************//


if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    // In production, use a more user-friendly error handler.
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios.
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();


