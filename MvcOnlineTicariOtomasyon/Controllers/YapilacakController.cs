using MvcOnlineTicariOtomasyon.Models.Sınıflar; // Model sınıflarını içe aktar
using System.Linq; // LINQ sorgulamaları için kütüphane
using System.Web.Mvc; // MVC için kütüphane

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class YapilacakController : Controller
    {
        // Veritabanı bağlamını temsil eden context nesnesi
        Context c = new Context();

        // GET: Yapilacak
        public ActionResult Index()
        {
            // Cariler tablosundaki kayıt sayısını al ve ViewBag'e ekle
            var deger1 = c.Carilers.Count().ToString();
            ViewBag.d1 = deger1;

            // Urunler tablosundaki kayıt sayısını al ve ViewBag'e ekle
            var deger2 = c.Uruns.Count().ToString();
            ViewBag.d2 = deger2;

            // Kategoris tablosundaki kayıt sayısını al ve ViewBag'e ekle
            var deger3 = c.Kategoris.Count().ToString();
            ViewBag.d3 = deger3;

            // Cariler tablosundaki farklı şehir sayısını al ve ViewBag'e ekle
            var deger4 = (from x in c.Carilers select x.sehir).Distinct().Count().ToString();
            ViewBag.d4 = deger4;

            // Yapilacaklar tablosundaki tüm kayıtları al
            var yapilacaklar = c.Yapilacaks.ToList();

            // Yapilacaklar listesini View'a döndür
            return View(yapilacaklar);
        }
    }
}
