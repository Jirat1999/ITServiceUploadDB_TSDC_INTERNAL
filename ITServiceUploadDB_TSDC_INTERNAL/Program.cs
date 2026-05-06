using ITServiceUploadDB_TSDC_INTERNAL;
using ITServiceUploadDB_TSDC_INTERNAL.Class;
using ITServiceUploadDB_TSDC_INTERNAL.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((hostContext, services) =>
    {
        var oConnectionConfig = hostContext.Configuration
            .GetSection("ConnectionConfig")
            .Get<cmlConnectionConfig>();

        string tJsonPath = hostContext.Configuration.GetValue<string>("FileSettings:JsonFilePath");
        string tExcelPath = hostContext.Configuration.GetValue<string>("FileSettings:ExcelFilePath");

        if (oConnectionConfig == null || string.IsNullOrEmpty(oConnectionConfig.tServerDB))
        {
            throw new Exception("Database Configuration is missing!");
        }
        services.AddSingleton<C_PRCxIDbConnectionFactory, cDbConnectionFactory>();
        services.AddSingleton<C_PRCxIJsonReaderService, cJsonReaderService>();
        services.AddSingleton<C_PRCxIExcelReaderService, cExcelReaderService>();
        services.AddSingleton<C_PRCxILocationRepository, cLocationRepository>();
        services.AddSingleton<C_PRCxILocationUpdateEnglishRepository, cLocationUpdateEnglishRepository>();

        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();