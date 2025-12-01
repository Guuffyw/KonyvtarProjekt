using KonyvtarProjektFrontend;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using KonyvtarShared;
using KonyvtarProjektFrontend.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5139") });
builder.Services.AddScoped<IBookServices, BookServices>();
builder.Services.AddScoped<IReaderServices, ReaderServices>();
builder.Services.AddScoped<ILoanServices, LoanServices>();
await builder.Build().RunAsync();
