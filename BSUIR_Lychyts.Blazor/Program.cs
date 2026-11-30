using BSUIR_Lychyts.Blazor.Components;
using BSUIR_Lychyts.Blazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient<IDataService, DataService>(sp =>
    new HttpClient
    {
        BaseAddress = new Uri(builder.Configuration["ApiUri"] ?? "https://localhost:7002/api/")
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();