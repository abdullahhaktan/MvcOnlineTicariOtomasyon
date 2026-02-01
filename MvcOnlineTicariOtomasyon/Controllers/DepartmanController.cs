using MvcOnlineTicariOtomasyon.Models.Sınıflar;
using System.Linq;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Bu controller için yetkilendirme gereklidir
    public class DepartmanController : Controller
    {
        // Veritabanı bağlamı
        Context c = new Context();

        // Departmanların listesini gösteren GET metodu
        public ActionResult Index()
        {
            // Aktif departmanları al
            var degerler = c.Departmans.Where(x => x.durum == true).ToList();
            return View(degerler); // Görünümü döndür
        }

        // Departman ekleme sayfasını gösteren GET metodu
        [Authorize(Roles = "A")] // Yalnızca "A" rolündekilerin erişimine izin ver
        [HttpGet]
        public ActionResult DepartmanEkle()
        {
            return View(); // Departman ekleme görünümünü döndür
        }

        // Departman ekleme işlemini gerçekleştiren POST metodu
        [HttpPost]
        public ActionResult DepartmanEkle(Departman d)
        {
            if (!ModelState.IsValid) // Model geçerli değilse
            {
                return View("DepartmanEkle"); // Departman ekleme görünümünü tekrar döndür
            }

            // Model geçerliyse, departmanı ekle ve durumunu güncelle
            d.durum = true; // Departman durumu aktif
            c.Departmans.Add(d); // Departmanı ekle
            c.SaveChanges(); // Değişiklikleri kaydet

            // TempData'ya başarı mesajı ekle
            TempData["SuccessMessage"] = "Departman başarıyla eklendi";

            // Index sayfasına yönlendir
            return RedirectToAction("Index");
        }

        // Departman silme işlemi
        public ActionResult DepartmanSil(int id)
        {
            var dep = c.Departmans.Find(id); // Silinecek departmanı bul
            dep.durum = false; // Departman durumunu pasif yap
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Index sayfasına yönlendir
        }

        // Departman bilgilerini getiren metot
        public ActionResult DepartmanGetir(int id)
        {
            var dpt = c.Departmans.Find(id); // Departmanı bul
            return View("DepartmanGetir", dpt); // Departman getirme görünümünü döndür
        }

        // Departman güncelleme işlemi
        public ActionResult DepartmanGuncelle(Departman p)
        {
            if (!ModelState.IsValid) // Model geçerli değilse
            {
                return View("DepartmanGetir"); // Departman getirme görünümünü tekrar döndür
            }

            // TempData'ya başarı mesajı ekle
            TempData["SuccessMessage"] = "Departman başarıyla güncellendi";

            var dept = c.Departmans.Find(p.id); // Güncellenecek departmanı bul
            dept.ad = p.ad; // Departmanın adını güncelle
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Index sayfasına yönlendir
        }

        // Departman detaylarını gösteren metot
        public ActionResult DepartmanDetay(int id)
        {
            var degerler = c.Personels.Where(x => x.departmanId == id).ToList(); // Departmana ait personelleri al
            var dpt = c.Departmans.Where(x => x.id == id).Select(y => y.ad).FirstOrDefault(); // Departman adını al
            ViewBag.d = dpt; // Departman adını ViewBag'e ata
            return View(degerler); // Personel listesini döndür
        }

        // Departmana ait personelin satışlarını gösteren metot
        public ActionResult DepartmanPersonelSatis(int id)
        {
            var degerler = c.SatisHarekets.Where(x => x.personelId == id).ToList(); // Personelin yaptığı satışları al
            var pers = c.Personels.Where(x => x.id == id).Select(y => y.ad + " " + y.soyad).FirstOrDefault(); // Personelin adını al
            ViewBag.dpers = pers; // Personel adını ViewBag'e ata
            return View(degerler); // Satış listesini döndür
        }
    }
}
