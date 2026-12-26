using AutoDealership.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<AutoDealership.Client.App>("#app");

var apiBase = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7085";

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(apiBase) });
builder.Services.AddScoped<GraphQlClient>();

await builder.Build().RunAsync();