using FreshVegCart.Apis;
using Microsoft.Extensions.Logging;
using Refit;

namespace FreshVegCart
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif
            ConfigureRefit(builder.Services);

            return builder.Build();
        }

        private static void ConfigureRefit(IServiceCollection services)
        {
            const string baseApiUrl = "https://3nbccts7-7116.uks1.devtunnels.ms";
            services.AddRefitClient<IProductApi>()
                .ConfigureHttpClient(SetHttpClient);
            services.AddRefitClient<IUserApi>(GetRefitSettings)
               .ConfigureHttpClient(SetHttpClient);
            services.AddRefitClient<IOrderApi>(GetRefitSettings)
               .ConfigureHttpClient(SetHttpClient);
            services.AddRefitClient<IAuthApi>()
               .ConfigureHttpClient(SetHttpClient);

            static void SetHttpClient(HttpClient httpClient) =>
                httpClient.BaseAddress = new Uri(baseApiUrl);

            static RefitSettings GetRefitSettings(IServiceProvider sp)
            {
                var settings = new RefitSettings();
                settings.AuthorizationHeaderValueGetter = (_,__) => Task.FromResult("TOKEN");
                return settings;
            }
        }
    }


}
