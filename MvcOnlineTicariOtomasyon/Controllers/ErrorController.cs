using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class ErrorController : Controller
    {
        // GET: Error - Hata sayfasını döndürür
        public ActionResult PageError()
        {
            // IIS özel hatalarının göz ardı edilmesini sağlar
            Response.TrySkipIisCustomErrors = true;
            return View(); // Hata görünümünü döndür
        }

        // 400 Bad Request hatası için işlem
        public ActionResult Page400()
        {
            Response.StatusCode = 400; // HTTP durum kodunu 400 olarak ayarla
            Response.TrySkipIisCustomErrors = true; // IIS özel hatalarının göz ardı edilmesini sağlar
            return View("PageError"); // Hata görünümünü döndür
        }

        // 403 Forbidden hatası için işlem
        public ActionResult Page403()
        {
            Response.StatusCode = 403; // HTTP durum kodunu 403 olarak ayarla
            Response.TrySkipIisCustomErrors = true; // IIS özel hatalarının göz ardı edilmesini sağlar
            return View("PageError"); // Hata görünümünü döndür
        }

        // 404 Not Found hatası için işlem
        public ActionResult Page404()
        {
            Response.StatusCode = 404; // HTTP durum kodunu 404 olarak ayarla
            Response.TrySkipIisCustomErrors = true; // IIS özel hatalarının göz ardı edilmesini sağlar
            return View("PageError"); // Hata görünümünü döndür
        }
    }
}
