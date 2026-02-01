using MvcOnlineTicariOtomasyon.Models.Sınıflar;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Bu controller'daki aksiyonlara sadece yetkilendirilmiş kullanıcılar erişebilir
    public class PersonelController : Controller
    {
        // Departmanların veritabanından çekilip, dropdown (select list) için hazırlanması
        List<SelectListItem> departmanFunk()
        {
            // Departmanlardan durumu aktif olanların adlarını ve ID'lerini seçiyoruz
            List<SelectListItem> deger1 = (from x in c.Departmans.Where(x => x.durum == true).ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.ad, // Dropdown'da gösterilecek departman adı
                                               Value = x.id.ToString() // Dropdown'da seçilecek değer (departman ID'si)
                                           }).ToList();
            ViewBag.dgr1 = deger1; // Hazırlanan liste ViewBag ile arayüze gönderiliyor
            return deger1;
        }

        // Veritabanı bağlantısı için Context sınıfından bir nesne oluşturuluyor
        Context c = new Context();

        // Personel listesini gösteren ana sayfa (Index)
        public ActionResult Index()
        {
            var degerler = c.Personels.ToList(); // Tüm personelleri veritabanından alıyoruz
            return View(degerler); // Personeller listesi view'e gönderiliyor
        }

        // Personel ekleme sayfası (GET)
        [HttpGet]
        public ActionResult PersonelEkle()
        {
            List<SelectListItem> deger1 = departmanFunk(); // Departmanları listeye ekliyoruz
            ViewBag.dgr1 = deger1; // Departman listesi arayüze gönderiliyor
            return View(); // Boş form view'e gönderiliyor
        }

        // Personel ekleme işlemi (POST)
        [HttpPost]
        public ActionResult PersonelEkle(Personel p)
        {
            // Formda geçersiz veriler varsa, sayfa tekrar yüklenir
            if (!ModelState.IsValid)
            {
                return View("PersonelEkle"); // Eğer model doğrulaması geçerli değilse, form tekrar gösterilir
            }

            // Eğer dosya yüklenmişse, dosya bilgilerini alıp sunucuda kaydediyoruz
            if (Request.Files.Count > 0 && Request.Files[0] != null && Request.Files[0].ContentLength > 0)
            {
                string dosyaAdi = Path.GetFileName(Request.Files[0].FileName); // Dosya adını alıyoruz
                string uzanti = Path.GetExtension(Request.Files[0].FileName); // Dosya uzantısını alıyoruz
                string yol = "/Image/" + dosyaAdi; // Dosyanın kaydedileceği yol
                Request.Files[0].SaveAs(Server.MapPath(yol)); // Dosya sunucuya kaydediliyor
                p.gorsel = "/Image/" + dosyaAdi; // Personel görseli kaydedilen yol olarak atanıyor
            }
            else
            {
                return RedirectToAction("Index"); // Eğer dosya yüklenmemişse, ana sayfaya yönlendiriliyor
            }

            c.Personels.Add(p); // Yeni personel veritabanına ekleniyor
            c.SaveChanges(); // Değişiklikler veritabanına kaydediliyor
            return RedirectToAction("Index"); // Personel ekleme işlemi bittikten sonra ana sayfaya yönlendiriliyor
        }

        // Personel bilgilerini getiren metot (GET)
        public ActionResult PersonelGetir(int id)
        {
            // Departmanları dropdown için hazırlıyoruz
            List<SelectListItem> deger1 = departmanFunk();
            ViewBag.dgr1 = deger1; // Departman listesi arayüze gönderiliyor
            var prs = c.Personels.Find(id); // Verilen ID'ye göre personeli veritabanından buluyoruz
            return View(prs); // Bulunan personel bilgisi view'e gönderiliyor
        }

        // Personel güncelleme işlemi (POST)
        public ActionResult PersonelGuncelle(Personel p)
        {
            // Model doğrulaması yapılır, geçerli değilse sayfa tekrar yüklenir
            if (!ModelState.IsValid)
            {
                return View("PersonelGetir"); // Eğer doğrulama geçersizse, sayfa tekrar gösterilir
            }

            // Eğer yeni bir dosya yüklenmişse, dosya bilgilerini alıp kaydediyoruz
            if (Request.Files.Count > 0)
            {
                string dosyaAdi = Path.GetFileName(Request.Files[0].FileName); // Dosya adını alıyoruz
                string uzanti = Path.GetExtension(Request.Files[0].FileName); // Dosya uzantısını alıyoruz
                string yol = "/Image/" + dosyaAdi; // Dosyanın kaydedileceği yol
                Request.Files[0].SaveAs(Server.MapPath(yol)); // Dosya sunucuya kaydediliyor
                p.gorsel = "/Image/" + dosyaAdi; // Personel görseli kaydedilen yol olarak atanıyor
            }

            // Güncellenen verileri bulup veritabanında düzenliyoruz
            var prsn = c.Personels.Find(p.id); // Personelin ID'si ile veritabanında ilgili kaydı buluyoruz
            prsn.ad = p.ad; // Adı güncelliyoruz
            prsn.soyad = p.soyad; // Soyadı güncelliyoruz
            prsn.gorsel = p.gorsel; // Görseli güncelliyoruz
            prsn.departmanId = p.departmanId; // Departman ID'sini güncelliyoruz
            c.SaveChanges(); // Değişiklikler veritabanına kaydediliyor
            return RedirectToAction("Index"); // Güncelleme işlemi tamamlandıktan sonra ana sayfaya yönlendiriliyor
        }

        // Tüm personelleri listeleyen metot
        public ActionResult PersonelListe()
        {
            var sorgu = c.Personels.ToList(); // Tüm personelleri veritabanından alıyoruz
            return View(sorgu); // Personel listesi view'e gönderiliyor
        }
    }
}
