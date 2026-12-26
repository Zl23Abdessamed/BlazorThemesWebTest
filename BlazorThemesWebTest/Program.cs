using BlazorThemesWebTest;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorThemes;
using BlazorThemes.Extensions;
using Microsoft.FluentUI.AspNetCore.Components;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// BlazorThemes 2.0.0: register the theme services
builder.Services.AddBlazorThemes();
builder.Services.AddFluentUIComponents();

await builder.Build().RunAsync();
