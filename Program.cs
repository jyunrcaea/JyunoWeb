using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using JyunoWeb;
using JyunoWeb.Engine;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton<PlaygroundState>();
builder.Services.AddSingleton<NextPlaygroundState>();

await builder.Build().RunAsync();
