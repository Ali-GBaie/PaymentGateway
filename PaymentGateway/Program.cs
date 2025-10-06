using Parbad.Builder;
using Parbad.Gateway.ParbadVirtual;
using Parbad.Gateway.ZarinPal;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddParbad().ConfigureGateways(gateways =>
    {
        // Real Payment Gateway Configuration
        gateways.AddZarinPal().WithAccounts(accounts =>
        {
            accounts.AddInMemory(account =>
            {
                account.MerchantId="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX";
                account.IsSandbox=true;
            });
        });

        // Virtual Payment Gateway Configuration
        gateways.AddParbadVirtual().WithOptions(option =>
        {
            option.GatewayPath="/parbad-virtual";
        });

    }).ConfigureHttpContext(httpContextBuilder =>
    {
        httpContextBuilder.UseDefaultAspNetCore();
    })
    .ConfigureStorage(storageBuilder =>
    {
        storageBuilder.UseMemoryCache();
    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if(!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseParbadVirtualGateway();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default" ,
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
