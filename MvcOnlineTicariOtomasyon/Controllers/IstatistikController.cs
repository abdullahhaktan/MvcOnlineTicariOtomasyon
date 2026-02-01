using MvcOnlineTicariOtomasyon.Models.Sınıflar; // Projeye ait modellerin bulunduğu namespace'i içeri aktarıyoruz
using System;
using System.Linq;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Kullanıcının doğrulanmış (login olmuş) olmasını zorunlu kılan bir özellik
    public class IstatistikController : Controller
    {
        // Veritabanı bağlantısını sağlamak için kullanılan Context sınıfından bir nesne oluşturuluyor
        Context c = new Context();

        // Ana istatistik sayfasını döndüren metot
        public ActionResult Index()
        {
            // Veritabanından istatistiksel veriler alınıp ViewBag üzerinden arayüze aktarılıyor
            ViewBag.d1 = c.Carilers.Count().ToString(); // Veritabanındaki toplam cari (müşteri) sayısı
            ViewBag.d2 = c.Uruns.Count().ToString(); // Veritabanındaki toplam ürün sayısı
            ViewBag.d3 = c.Personels.Count().ToString(); // Veritabanındaki toplam personel sayısı
            ViewBag.d4 = c.Kategoris.Count().ToString(); // Veritabanındaki toplam kategori sayısı
            ViewBag.d5 = c.Uruns.Sum(x => x.stok).ToString(); // Veritabanındaki toplam stok miktarı
            ViewBag.d6 = c.Uruns.Select(x => x.marka).Distinct().Count().ToString(); // Farklı marka sayısı
            ViewBag.d7 = c.Uruns.Count(x => x.stok <= 20).ToString(); // Stok miktarı 20'nin altında olan ürün sayısı
            ViewBag.d8 = (from x in c.Uruns orderby x.satisFiyat descending select x.ad).FirstOrDefault(); // En yüksek satış fiyatına sahip ürün adı
            ViewBag.d9 = (from x in c.Uruns orderby x.satisFiyat descending select x.ad).FirstOrDefault(); // En yüksek satış fiyatına sahip ürün adı (tekrar)
            ViewBag.d10 = c.Uruns.Count(x => x.ad == "Buzdolabı").ToString(); // "Buzdolabı" adlı ürün sayısı
            ViewBag.d11 = c.Uruns.Count(x => x.ad == "Laptop").ToString(); // "Laptop" adlı ürün sayısı
            ViewBag.d12 = c.Uruns.GroupBy(x => x.marka).OrderByDescending(z => z.Count()).Select(x => x.Key).FirstOrDefault(); // Veritabanındaki en çok bulunan marka
            var deger13 = c.SatisHarekets.GroupBy(x => x.urunId).OrderByDescending(z => z.Count()).Select(y => y.Key).FirstOrDefault(); // En çok satılan ürünün ID'si
            var dgr13 = c.Uruns.Find(deger13); // En çok satılan ürünün bilgileri veritabanından çekilir
            ViewBag.d13 = dgr13?.ad; // En çok satılan ürünün adı
            ViewBag.d14 = c.SatisHarekets.Sum(x => x.toplamTutar).ToString(); // Veritabanındaki toplam satış tutarı
            DateTime bugun = DateTime.Today; // Bugünün tarihi alınıyor
            ViewBag.d15 = c.SatisHarekets.Count(x => x.tarih == bugun).ToString(); // Bugün yapılan satış sayısı
            ViewBag.d16 = c.SatisHarekets.Where(x => x.tarih == bugun).Sum(y => y.toplamTutar).ToString(); // Bugün yapılan toplam satış tutarı

            // İstatistik verileri arayüze gönderilerek view'e dönülür
            return View();
        }

        // Kolay tablolar sayfası
        public ActionResult KolayTablolar()
        {
            // Şehirlere göre carileri (müşterileri) gruplandırıp şehir bazlı sayıları çekiyoruz
            var sorgu = from x in c.Carilers
                        group x by x.sehir into g
                        select new SinifGrup
                        {
                            sehir = g.Key, // Şehir ismi
                            sayi = g.Count() // O şehirdeki cari sayısı
                        };
            return View(sorgu.ToList()); // Gruplanan veriler listeye çevrilerek view'e gönderiliyor
        }

        // Personel departman sayısını gösteren partial view
        public PartialViewResult Partial1()
        {
            // Personelleri departman adına göre gruplandırıp her bir departmandaki personel sayısını alıyoruz
            var sorgu2 = from x in c.Personels
                         group x by x.Departman.ad into g
                         select new SinifGrup2
                         {
                             departman = g.Key, // Departman adı
                             sayi = g.Count() // O departmandaki personel sayısı
                         };
            return PartialView(sorgu2.ToList()); // Sonuçları partial view'e gönderiyoruz
        }

        // Cari listesini gösteren partial view
        public PartialViewResult Partial2()
        {
            // Tüm carileri (müşterileri) liste şeklinde veritabanından alıp partial view'e gönderiyoruz
            var sorgu = c.Carilers.ToList();
            return PartialView(sorgu); // Cari listesi partial view'e gönderiliyor
        }

        // Ürün listesini gösteren partial view
        public PartialViewResult Partial3()
        {
            // Veritabanındaki tüm ürünleri liste şeklinde alıp partial view'e gönderiyoruz
            var sorgu = c.Uruns.ToList();
            return PartialView(sorgu); // Ürün listesi partial view'e gönderiliyor
        }

        // Markalara göre ürün sayısını gösteren partial view
        public PartialViewResult Partial4()
        {
            // Ürünleri markaya göre gruplandırıp her markanın kaç ürünü olduğunu alıyoruz
            var sorgu = from x in c.Uruns
                        group x by x.marka into g
                        select new SinifGrup3
                        {
                            marka = g.Key, // Marka adı
                            sayi = g.Count(), // O markaya ait ürün sayısı
                        };


            return PartialView(sorgu.ToList()); // Markalara göre ürün sayısı partial view'e gönderiliyor
        }

        // Kategorilere göre ürün sayısını gösteren partial view
        public ActionResult Partial5()
        {
            // Ürünleri kategorilerine göre gruplandırıp her kategoride kaç ürün olduğunu alıyoruz
            var sorgu = from x in c.Uruns
                        group x by x.Kategori.ad into g
                        select new SinifGrup4
                        {
                            kategori = g.Key, // Kategori adı
                            sayi = g.Count(), // O kategorideki ürün sayısı
                        };
            return PartialView(sorgu.ToList()); // Kategorilere göre ürün sayısı partial view'e gönderiliyor
        }
    }
}
