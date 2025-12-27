using GHARpe.AdminPortal;
using GHARpe.AdminPortal.Services;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Configure HTTP client for API communication with authentication
builder.Services.AddTransient<AuthenticatedHttpClientHandler>();
var apiHostUrl = builder.Configuration.GetSection("ApiSettings")["ApiHostUrl"];
builder.Services.AddHttpClient("API", client =>
{
    client.BaseAddress = new Uri(apiHostUrl);
}).AddHttpMessageHandler<AuthenticatedHttpClientHandler>();

// Register API service
builder.Services.AddScoped<IApiService, ApiService>(sp => 
    new ApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"), sp.GetRequiredService<IJSRuntime>()));

// Register HTTP client for components
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"));

// Register Toast service
builder.Services.AddScoped<IToastService, ToastService>();

// Add authorization services
builder.Services.AddAuthorizationCore();

// Add authentication services
builder.Services.AddScoped<GHARpe.AdminPortal.Services.AuthenticationStateProvider>();
builder.Services.AddScoped<Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider>(sp => sp.GetRequiredService<GHARpe.AdminPortal.Services.AuthenticationStateProvider>());


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
