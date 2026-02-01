using MvcOnlineTicariOtomasyon.Models.Sınıflar;
using System;
using System.Linq;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Kullanıcının yetkisi doğrulandıktan sonra bu controller'a erişmesine izin verir
    public class FaturaController : Controller
    {
        // Veritabanı bağlantısını temsil eden context nesnesi
        Context c = new Context();

        // GET: Fatura - Fatura listesini gösterir
        public ActionResult Index()
        {
            var degerler = c.Faturalars.Where(x => x.durum == true).ToList(); // Aktif faturaları al
            return View(degerler); // Faturaları görüntüle
        }

        // Fatura ekleme formunu döndürür
        [HttpGet]
        public ActionResult FaturaEkle()
        {
            return View(); // Fatura ekleme formunu döndür
        }

        // Fatura ekleme işlemi
        [HttpPost]
        public ActionResult FaturaEkle(Faturalar f)
        {
            // Model geçerli değilse formu yeniden göster
            if (!ModelState.IsValid)
            {
                return View("FaturaEkle");
            }

            f.durum = true; // Faturanın durumunu aktif olarak ayarla
            c.Faturalars.Add(f); // Faturayı veritabanına ekle
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Ana fatura listesine yönlendir
        }

        // Belirtilen ID ile faturayı bulur
        public ActionResult FaturaGetir(int id)
        {
            var fatura = c.Faturalars.Find(id); // Belirtilen ID ile faturayı bul
            return View("FaturaGetir", fatura); // Faturayı görüntüle
        }

        // Fatura güncelleme işlemi
        public ActionResult FaturaGuncelle(Faturalar f)
        {
            // Model geçerli değilse formu yeniden göster
            if (!ModelState.IsValid)
            {
                return View("FaturaGetir");
            }

            var fatura = c.Faturalars.Find(f.id); // Güncellenecek faturayı bul
            // Fatura bilgilerini güncelle
            fatura.seriNo = f.seriNo;
            fatura.sıraNo = f.sıraNo;
            fatura.saat = f.saat;
            fatura.tarih = f.tarih;
            fatura.teslimAlan = f.teslimAlan;
            fatura.teslimEden = f.teslimEden;
            fatura.vergiDairesi = f.vergiDairesi;
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Ana fatura listesine yönlendir
        }

        // Fatura kalemlerini görüntüler
        public ActionResult FaturaDetay()
        {
            var degerler = c.FaturaKalems.ToList(); // Tüm fatura kalemlerini al
            return View(degerler); // Fatura kalemlerini görüntüle
        }

        // Yeni fatura kalemi ekleme formunu döndürür
        [HttpGet]
        public ActionResult YeniKalem()
        {
            return View(); // Yeni fatura kalemi ekleme formunu döndür
        }

        // Yeni fatura kalemi ekleme işlemi
        [HttpPost]
        public ActionResult YeniKalem(FaturaKalem p)
        {
            c.FaturaKalems.Add(p); // Yeni kalemi veritabanına ekle
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Ana fatura listesine yönlendir
        }

        // Dinamik fatura ve kalem verilerini alır
        public ActionResult Dinamik()
        {
            Class4 cs = new Class4();
            cs.deger1 = c.Faturalars.ToList(); // Faturaları al
            cs.deger2 = c.FaturaKalems.ToList(); // Fatura kalemlerini al
            return View(cs); // Verileri görüntüle
        }

        // Yeni fatura kaydetme işlemi
        public ActionResult FaturaKaydet(string seriNo, string sıraNo, DateTime tarih, string vergiDairesi,
            string saat, string teslimEden, string teslimAlan, string toplam, FaturaKalem[] kalemler)
        {
            // Yeni fatura oluştur
            Faturalar f = new Faturalar
            {
                seriNo = seriNo,
                sıraNo = sıraNo,
                tarih = tarih,
                vergiDairesi = vergiDairesi,
                saat = saat,
                teslimAlan = teslimAlan,
                teslimEden = teslimEden,
                toplam = decimal.Parse(toplam) // Toplamı decimal olarak ayarla
            };
            c.Faturalars.Add(f); // Faturayı veritabanına ekle

            // Fatura kalemlerini ekle
            foreach (var x in kalemler)
            {
                FaturaKalem fk = new FaturaKalem
                {
                    aciklama = x.aciklama,
                    birimFiyat = x.birimFiyat,
                    faturaId = x.faturaId,
                    miktar = x.miktar,
                    tutar = x.tutar
                };
                c.FaturaKalems.Add(fk); // Kalemi veritabanına ekle
            }
            c.SaveChanges(); // Değişiklikleri kaydet
            return Json("İşlem Başarılı", JsonRequestBehavior.AllowGet); // Başarılı yanıt döndür
        }
    }
}
