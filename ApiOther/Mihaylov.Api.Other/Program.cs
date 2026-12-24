using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mihaylov.Api.Other.Contracts.Cluster.Interfaces;
using Mihaylov.Api.Other.Database.Cluster;
using Mihaylov.Api.Other.Database.Shows;
using Mihaylov.Common;

namespace Mihaylov.Api.Other
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            AddServices(builder.Services);

            var app = builder.Build();

            Configure(app);

            app.Run();
        }

        private static void AddServices(IServiceCollection services)
        {
            services.AddSwaggerCustom("v1", "v1", "Other API", "Miscellaneous Endpoints API", true);

            services.AddControllers();
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = actionContext =>
                {
                    return new BadRequestObjectResult(actionContext.ModelState);
                };
            });

            services.AddHealthChecks()
                    .AddDbContextCheck<MihaylovOtherShowDbContext>("Show DB", tags: [HealthCheckExtensions.ReadyTag])
                    .AddDbContextCheck<MihaylovOtherClusterDbContext>("Cluster DB", tags: [HealthCheckExtensions.ReadyTag])
                    .AddClientCheck<INexusApiService>("Nexus", c => c.IsHealthyAsync(), tags: [HealthCheckExtensions.DependenciesTag]);

            services.AddModuleInfo();
            services.AddEndpointsApiExplorer();
            services.AddMemoryCache();

            // Add-Migration <name> -Context MihaylovOtherShowDbContext -V -Project Mihaylov.Api.Other.Database -StartupProject Mihaylov.Api.Other
            // Add-Migration <name> -Context MihaylovOtherClusterDbContext -V -Project Mihaylov.Api.Other.Database -StartupProject Mihaylov.Api.Other

            services.AddHttpContextAccessor();
            services.AddOtherDatabase(sp => sp.GetUser()?.GetName(), opt =>
                {
                    opt.ServerAddress = Config.GetEnvironmentVariable("DB_Other_Address", "192.168.1.100");
                    opt.DatabaseName = Config.GetEnvironmentVariable("DB_Other_Name", "Mihaylov_OtherDb");
                    opt.UserName = Config.GetEnvironmentVariable("DB_Other_UserName", "");
                    opt.Password = Config.GetEnvironmentVariable("DB_Other_Password", "");
                })
                .MigrateDatabase<MihaylovOtherShowDbContext>(true)
                .MigrateDatabase<MihaylovOtherClusterDbContext>(true)
                .AddOtherRepositories()
                .AddOtherServices(
                nexus =>
                {
                    nexus.BaseUrl = Config.GetEnvironmentVariable("Nexus_Base_Url");
                    nexus.Username = Config.GetEnvironmentVariable("Nexus_Username");
                    nexus.Password = Config.GetEnvironmentVariable("Nexus_Password");
                    nexus.SkippedVersionCount = Config.GetEnvironmentVariable("Nexus_Skipped_Version_Count", int.TryParse, 3);
                    nexus.SkippedVersionMonthsAge = Config.GetEnvironmentVariable<int>("Nexus_Skipped_Version_Months_Age", int.TryParse, 6);
                },
                kube =>
                {
                    kube.ServiceHost = Config.GetEnvironmentVariable("Kubernetes_Service_Host", string.Empty);
                    kube.ServicePort = Config.GetEnvironmentVariable("Kubernetes_Service_Port", "6443");
                    kube.ConfigPath = Config.GetEnvironmentVariable("Kubernetes_Config_Path", string.Empty);
                },
                processConfig =>
                {
                    processConfig.CmdPath = Config.GetEnvironmentVariable("Velero_Cmd_Path", "cmd");
                    processConfig.CmdArguments = Config.GetEnvironmentVariable("Velero_Cmd_Arguments", "/c");
                },
                veleroConfig =>
                {
                    veleroConfig.VeleroPath = Config.GetEnvironmentVariable("Velero_Path");
                },
                kopiaConfig =>
                {
                    kopiaConfig.KopiaPath = Config.GetEnvironmentVariable("Kopia_Path");
                },
                immich =>
                {
                    immich.BaseUrl = Config.GetEnvironmentVariable("Immich_Base_Url");
                    immich.ApiKey = Config.GetEnvironmentVariable("Immich_Api_Key");
                },
                playwright =>
                {
                    playwright.ServerUrl = Config.GetEnvironmentVariable("Playwright_Url");
                },
                weather =>
                {
                    var cities = Config.GetEnvironmentVariable("Weather_Api_Cities", "Sofia");
                    var cityList = cities.Split([';', ',', ' '], StringSplitOptions.RemoveEmptyEntries);

                    weather.BaseUrl = Config.GetEnvironmentVariable("WeatherApi_Url");
                    weather.AppId = Config.GetEnvironmentVariable("WeatherApi_AppId");
                    weather.Cities = cityList;
                    weather.MetricUnits = Config.GetEnvironmentVariable<bool>("Weather_Api_MetricUnits", bool.TryParse, true);
                    weather.Language = Config.GetEnvironmentVariable("Weather_Api_Language", "bg");
                });

            services.AddClientJwtAuthentication(null, opt =>
            {
                opt.Secret = Config.GetEnvironmentVariable("JWT_AUTHENTICATION_SECRET", "abc");
                opt.Issuer = Config.GetEnvironmentVariable("JWT_ISSUER", string.Empty);
                opt.Audience = Config.GetEnvironmentVariable("JWT_AUDIENCE", string.Empty);
                opt.NameClaimType = ClaimMap.GetClaim(Config.GetEnvironmentVariable("JWT_NameClaim", string.Empty));
            });
        }

        private static void Configure(IApplicationBuilder app)
        {
            app.UseSwaggerCustom("APP_Scheme", "APP_PathPrefix", "v1", "Other API V1");

            app.UseRouting();
            app.UseCors(x => x.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader());

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            //app.InitializeOtherDependencies<Program>();
        }
    }
}
