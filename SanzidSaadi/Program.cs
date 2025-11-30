using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SanzidSaadi.Infrastructure;
using SanzidSaadi.Shared;
using SanzidSaadi.Utils;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.GetSection("DbSettings").Bind(AppSettings.DbSettings);

builder.Services.RegisterServices();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();

app.Run();
