using MvcOnlineTicariOtomasyon.Models.Sınıflar; // Model sınıflarını içe aktar
using System.Linq; // LINQ sorgulamaları için kütüphane
using System.Web.Mvc; // MVC için kütüphane

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Kullanıcı kimlik doğrulaması gerektirir
    public class UrunDetayController : Controller
    {
        // Veritabanı bağlamını temsil eden context nesnesi
        Context c = new Context();

        // Ürün detaylarının görüntüleneceği ana sayfa
        public ActionResult Index()
        {
            Class1 cs = new Class1(); // Class1 tipinde bir nesne oluştur

            // Belirli bir ürünü ve detayı almak için sorgular
            cs.Deger1 = c.Uruns.Where(x => x.id == 1).ToList(); // Ürün ID'si 1 olan ürünleri al
            cs.Deger2 = c.Detays.Where(y => y.detayId == 1).ToList(); // Detay ID'si 1 olan detayları al

            return View(cs); // Class1 nesnesini view'e döndür
        }
    }
}
