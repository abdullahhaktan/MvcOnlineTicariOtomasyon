// Gerekli kütüphaneler dahil ediliyor
using MvcOnlineTicariOtomasyon.Models.Sınıflar;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    // Bu Controller'da sadece yetkili kullanıcılar işlem yapabilir
    [Authorize]
    public class CariController : Controller
    {
        // Veritabanı ile etkileşim için context oluşturuluyor
        Context c = new Context();

        // Belirtilen id'ye göre Cariler tablosundan cari kaydı getiren metod
        Cariler cariGetir1(int id)
        {
            var cari = c.Carilers.Find(id); // id'ye göre cari kaydı bulunuyor
            return cari; // bulunan cari kaydı döndürülüyor
        }

        // GET: Cari - Cari index sayfası
        public ActionResult Index()
        {
            // Carilers tablosunda durumu aktif (true) olan tüm kayıtları getirir
            var degerler = c.Carilers.Where(x => x.durum == true).ToList();
            return View(degerler); // cariler listesi view'a gönderiliyor
        }

        // Cari ekleme sayfasının GET metodu
        [HttpGet]
        public ActionResult CariEkle()
        {
            // Şehirler listesi dosyadan okunuyor ve view'a gönderiliyor
            List<string> sehirler = GetSehirlerFromFile();
            ViewBag.sehirler = sehirler;
            return View(); // Cari ekleme sayfası döndürülüyor
        }

        // Dosyadan şehirleri okuyan metot
        private List<string> GetSehirlerFromFile()
        {
            List<string> sehirler = new List<string>(); // Şehirler listesi oluşturuluyor
            string filePath = Server.MapPath("~/sehirler.txt"); // Dosya yolu belirleniyor

            // Dosya mevcutsa okunuyor
            if (System.IO.File.Exists(filePath))
            {
                string[] lines = System.IO.File.ReadAllLines(filePath); // Dosyadaki tüm satırlar okunuyor
                foreach (var line in lines)
                {
                    sehirler.Add(line.Trim()); // Her satır listeye ekleniyor (boşluklar temizlenerek)
                }
            }

            return sehirler; // Şehirler listesi döndürülüyor
        }

        // Cari ekleme sayfasının POST metodu
        [HttpPost]
        public ActionResult CariEkle(Cariler p)
        {
            // Model geçerli değilse aynı sayfa tekrar gösteriliyor
            if (!ModelState.IsValid)
            {
                return View("CariEkle");
            }

            // Cari başarıyla eklendi mesajı ekleniyor
            TempData["SuccessMessage"] = "Cari başarıyla eklendi";

            p.durum = true; // Eklenen carinin durumu aktif olarak işaretleniyor
            c.Carilers.Add(p); // Yeni cari kaydı veritabanına ekleniyor
            c.SaveChanges(); // Veritabanına kaydediliyor
            return RedirectToAction("Index"); // İşlem tamamlandıktan sonra index sayfasına yönlendiriliyor
        }

        // Cari silme işlemi
        public ActionResult CariSil(int id)
        {
            var cari = c.Carilers.Find(id); // Silinecek cari bulunuyor
            cari.durum = false; // Cari pasif hale getiriliyor (silme işlemi)
            c.SaveChanges(); // Değişiklikler kaydediliyor
            return RedirectToAction("Index"); // İşlem sonrası index sayfasına yönlendiriliyor
        }

        // Cari bilgilerini getiren ve güncelleme sayfasını gösteren metod
        public ActionResult CariGetir(int id)
        {
            // Şehirler listesi dosyadan okunuyor ve view'a gönderiliyor
            List<string> sehirler = GetSehirlerFromFile();
            ViewBag.sehirler = sehirler;
            var cari = c.Carilers.Find(id); // Güncellenecek cari bulunuyor
            return View("CariGetir", cari); // Cari bilgileri güncelleme sayfasına gönderiliyor
        }

        // Cari güncelleme işlemi
        [HttpPost]
        public ActionResult CariGuncelle(Cariler p, int urunId)
        {
            // Model geçerli değilse aynı sayfa tekrar gösteriliyor
            if (!ModelState.IsValid)
            {
                return View("CariGetir");
            }

            // Cari başarıyla güncellendi mesajı ekleniyor
            TempData["SuccessMessage"] = "Cari basariyla guncellendi";

            // Güncellenecek cari kaydı bulunuyor
            var cari = c.Carilers.Find(urunId);
            // Cari bilgileri güncelleniyor
            cari.ad = p.ad;
            cari.soyad = p.soyad;
            cari.sehir = p.sehir;
            cari.mail = p.mail;
            cari.telefonNo = p.telefonNo;
            cari.meslek = p.meslek;

            c.SaveChanges(); // Değişiklikler kaydediliyor
            return RedirectToAction("Index"); // Güncelleme sonrası index sayfasına yönlendiriliyor
        }

        // Müşteri satışlarını listeleyen metot
        public ActionResult MusteriSatis(int id)
        {
            // Belirtilen cari id'sine göre satış hareketleri getiriliyor
            var degerler = c.SatisHarekets.Where(x => x.cariId == id).ToList();
            // Cari adı ve soyadı bulunuyor ve ViewBag'e ekleniyor
            var cr = c.Carilers.Where(x => x.id == id).Select(y => y.ad + " " + y.soyad).FirstOrDefault();
            ViewBag.cari = cr; // Cari bilgisi ViewBag'e ekleniyor
            return View(degerler); // Satış hareketleri view'a gönderiliyor
        }
    }
}
