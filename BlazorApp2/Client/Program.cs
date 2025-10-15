using BlazorApp2.Client;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

// Create a new WebAssembly host builder using the default configuration (loads settings, environment, etc.)
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Register the root Blazor component <App> and tell it to render inside the HTML element with id="app"
builder.RootComponents.Add<App>("#app");

// Register the <HeadOutlet> component, which lets Blazor dynamically add content (like meta tags) into the <head> section
builder.RootComponents.Add<HeadOutlet>("head::after");

// Add a scoped HttpClient service that automatically uses the base URL of the hosted app
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Build the WebAssembly host and run the application
await builder.Build().RunAsync();

