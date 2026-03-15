using Telerik.Reporting.Cache.File;
using Telerik.Reporting.Services;
using Telerik.Reporting.Services.AspNetCore;

// Ép load assembly WebServiceDataSource vào runtime
AppDomain.CurrentDomain.Load("Telerik.Reporting.WebServiceDataSource");

System.Net.Http.HttpClient.DefaultProxy = 
    new System.Net.WebProxy("http://127.0.0.1:8888");
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("VueCors", policy =>
        policy
            .WithOrigins(
                "http://localhost:5173",
                "https://your-vue-app.com"
            )
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddSingleton<IReportServiceConfiguration>(sp =>
    new ReportServiceConfiguration
    {
        ReportingEngineConfiguration = builder.Configuration,
        HostAppId  = "DashboardReportingApp",
        Storage    = new FileStorage(),
        ReportSourceResolver = new UriReportSourceResolver(
            Path.Combine(builder.Environment.ContentRootPath, "Reports")
        )
    });

var app = builder.Build();

app.UseCors("VueCors");
app.UseAuthorization();
app.MapControllers();

app.Run();