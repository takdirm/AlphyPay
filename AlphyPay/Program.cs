using AlphyPay.Config;
using AlphyPay.Services;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add custom appsettings.json from conf directory
builder.Configuration   
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("conf/appsettings.json", optional: false, reloadOnChange: true);
builder.Services.Configure<AppSettings>(builder.Configuration);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<IHttpClientService, HttpClientService>();
builder.Services.AddScoped<IBankingService, BankingService>();
builder.Services.AddScoped<IAlphyPayService, AlphyPayService>();


// Configure Kestrel using configuration binding
builder.WebHost.ConfigureKestrel((context, options) =>
{
    var port = context.Configuration.GetValue<int?>("Port") ?? 5000;
    options.ListenAnyIP(port);
});

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddLog4Net("conf/log4net.config");

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseStaticFiles(); // <-- Place before MapControllers
app.UseAuthorization();
app.MapControllers();

// Redirect root URL to Swagger UI
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        context.Response.Redirect("/swagger/index.html");
        return;
    }
    await next();
});

app.Run();

