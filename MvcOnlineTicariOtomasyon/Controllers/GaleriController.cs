using MvcOnlineTicariOtomasyon.Models.Sınıflar;
using System.Linq;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Kullanıcının yetkisi doğrulandıktan sonra bu controller'a erişmesine izin verir
    public class GaleriController : Controller
    {
        // Veritabanı bağlantısını temsil eden context nesnesi
        Context c = new Context();

        // GET: Galeri - Galeri sayfasını gösterir
        public ActionResult Index()
        {
            // Aktif ürünleri al
            var degerler = c.Uruns.Where(x => x.durum == true).ToList();
            return View(degerler); // Ürünleri galeri görünümünde göster
        }
    }
}
