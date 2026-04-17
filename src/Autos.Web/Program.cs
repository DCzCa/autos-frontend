using Autos.Web.Services;
using Autos.Web.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection(ApiSettings.SectionName));
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<AutosApiClient>((serviceProvider, client) =>
{
    var apiSettings = serviceProvider
        .GetRequiredService<IConfiguration>()
        .GetSection(ApiSettings.SectionName)
        .Get<ApiSettings>() ?? new ApiSettings();

    client.BaseAddress = new Uri(apiSettings.BaseUrl);
    client.DefaultRequestHeaders.Accept.Clear();
    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Autos}/{action=Index}/{id?}");

app.Run();
