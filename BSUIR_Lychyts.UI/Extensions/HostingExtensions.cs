using BSUIR_Lychyts.UI.Models;
using BSUIR_Lychyts.UI.Services.CategoryService;
using BSUIR_Lychyts.UI.Services.ProductService;
using BSUIR_Lychyts.UI.Services.FileService;
using BSUIR_Lychyts.UI.HelperClasses;
using BSUIR_Lychyts.UI.Services.Authentication;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Lychyts.UI.Extensions
{
    public static class HostingExtensions
    {
        public static void RegisterCustomServices(this WebApplicationBuilder builder)
        {
            var uriData = builder.Configuration.GetSection("UriData").Get<UriData>() ?? new UriData();
            var apiUri = new Uri(uriData.ApiUri);

            builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(opt =>
            {
                opt.BaseAddress = apiUri;
            });

            builder.Services.AddHttpClient<IProductService, ApiProductService>(opt =>
            {
                opt.BaseAddress = apiUri;
            });

            builder.Services.AddHttpClient<IFileService, ApiFileService>(opt =>
            {
                opt.BaseAddress = new Uri($"{uriData.ApiUri}Files/");
            });
            builder.Services.Configure<KeycloakData>(builder.Configuration.GetSection("Keycloak"));
            builder.Services.AddHttpClient<ITokenAccessor, KeycloakTokenAccessor>();
            builder.Services.AddHttpClient<IAuthService, KeycloakAuthService>();



        }
    }
}