using System.Web.Mvc;
using System.Web.Routing;

namespace MvcOnlineTicariOtomasyon
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "KargoDetay",
                url: "Kargo/KargoDetayGir/{id}/{tarihZaman}",
                defaults: new { controller = "Kargo", action = "KargoDetayGir", id = UrlParameter.Optional, tarihZaman = UrlParameter.Optional }
            );

            // Genel route tanımınız burada kalabilir
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );


        }
    }
}
