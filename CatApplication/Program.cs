using CatApplication.Components;
using CatApplication.Options;
using CatApplication.Services;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.Configure<TheCatApiOptions>(builder.Configuration.GetSection(TheCatApiOptions.SectionName));

builder.Services.AddHttpClient<ICatApiService, CatApiService>((serviceProvider, httpClient) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<TheCatApiOptions>>().Value;
    if (string.IsNullOrWhiteSpace(options.BaseUrl))
    {
        throw new InvalidOperationException("La configuración TheCatApi: BaseUrl es requerida");
    }

    httpClient.BaseAddress = new Uri(options.BaseUrl, UriKind.Absolute);
    httpClient.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
    if (!string.IsNullOrWhiteSpace(options.ApiKey) && !string.Equals(options.ApiKey, "TU_API_KEY_AQUI", StringComparison.OrdinalIgnoreCase))
    {
        httpClient.DefaultRequestHeaders.Add("x-api-key", options.ApiKey);
    }
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
