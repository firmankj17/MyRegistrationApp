using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Configuration;
using MyApp.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

using var http = new HttpClient
{
    BaseAddress =
        new Uri(builder.HostEnvironment.BaseAddress)
};

var configJson =
    await http.GetStringAsync("appsettings.json");

var config = new ConfigurationBuilder()
    .AddJsonStream(
        new MemoryStream(
            System.Text.Encoding.UTF8.GetBytes(configJson)))
    .Build();

var apiBaseUrl = config["ApiSettings:BaseUrl"];

builder.Services.AddScoped<AuthenticationService>();

builder.Services.AddBlazoredLocalStorage();

builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<
    AuthenticationStateProvider,
    CustomAuthStateProvider>();

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl!)
});

await builder.Build().RunAsync();