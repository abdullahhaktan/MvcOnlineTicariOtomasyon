using System.Web.Mvc; // MVC için kütüphane

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Bu controller için kullanıcı kimlik doğrulaması gerektirir
    public class SatısHareketController : Controller
    {
        // GET: SatısHareket
        public ActionResult Index()
        {
            // Ana sayfayı döndürür (Satış hareketlerinin listeleneceği yer)
            return View();
        }
    }
}
