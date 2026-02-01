using MvcOnlineTicariOtomasyon.Models.Sınıflar;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Helpers;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Kullanıcının yetkisi doğrulandıktan sonra bu controller'a erişmesine izin verir
    public class GrafikController : Controller
    {
        // GET: Grafik
        public ActionResult Index()
        {
            // Grafik ana sayfasını döner
            return View();
        }

        public ActionResult Index2()
        {
            // Yeni bir grafik oluştur
            var grafikciz = new Chart(600, 600);
            grafikciz.AddTitle("Kategori - Ürün Stok Sayısı")
                .AddLegend("Stok")
                .AddSeries(
                    chartType: "Pie", // Grafik türü
                    name: "Değerler",
                    xValue: new[] { "Mobilya", "Ofis Eşyaları", "Bilgisayar" }, // X değerleri
                    yValues: new[] { 85, 66, 98 } // Y değerleri
                )
            .Write(); // Grafiği oluştur

            // Grafiği jpeg formatında döner
            return File(grafikciz.ToWebImage().GetBytes(), "image/jpeg");
        }

        Context c = new Context(); // Veritabanı bağlantısını temsil eden context nesnesi

        public ActionResult Index3()
        {
            // Stok verilerini grafik olarak göstermek için hazırlanıyor
            ArrayList xValue = new ArrayList(); // X değerleri için liste
            ArrayList yValue = new ArrayList(); // Y değerleri için liste
            var sonuclar = c.Uruns.ToList(); // Tüm ürünleri al

            // X ve Y değerlerini doldur
            sonuclar.ToList().ForEach(x => xValue.Add(x.ad)); // Ürün adlarını ekle
            sonuclar.ToList().ForEach(y => yValue.Add(y.stok)); // Stok değerlerini ekle

            // Grafik oluştur
            var grafik = new Chart(width: 500, height: 500)
                .AddTitle("Stoklar") // Başlık ekle
                .AddSeries(chartType: "Column", name: "Stok", xValue: xValue, yValues: yValue); // Grafik serisi ekle

            // Grafiği jpeg formatında döner
            return File(grafik.ToWebImage().GetBytes(), "image/jpeg");
        }

        public ActionResult Index4()
        {
            // Grafik 4 ana sayfasını döner
            return View();
        }

        public ActionResult VisualizeUrunResult()
        {
            // Ürün listesini JSON formatında döner
            return Json(urunListesi(), JsonRequestBehavior.AllowGet);
        }

        public List<sinif1> urunListesi()
        {
            // Ürün listesini oluşturan metot
            List<sinif1> snf = new List<sinif1>();

            // Örnek ürünler ekle
            snf.Add(new sinif1() { urunAd = "Bilgisayar", stok = 120 });
            snf.Add(new sinif1() { urunAd = "Beyaz Eşya", stok = 150 });
            snf.Add(new sinif1() { urunAd = "Mobilya", stok = 150 });
            snf.Add(new sinif1() { urunAd = "Küçük Ev Aletleri", stok = 150 });
            snf.Add(new sinif1() { urunAd = "Mobil Cihazlar", stok = 150 });

            return snf; // Ürün listesini döner
        }

        public ActionResult Index5()
        {
            // Grafik 5 ana sayfasını döner
            return View();
        }

        public ActionResult VisualizeUrunResult2()
        {
            // İkinci ürün listesini JSON formatında döner
            return Json(UrunListesi2(), JsonRequestBehavior.AllowGet);
        }

        public List<sinif2> UrunListesi2()
        {
            // Veritabanından ürün listesini oluşturan metot
            List<sinif2> snf = new List<sinif2>();
            using (var c = new Context())
            {
                // Ürün verilerini al ve listeye ekle
                snf = c.Uruns.Select(x => new sinif2
                {
                    urn = x.ad, // Ürün adını ekle
                    stk = x.stok // Stok miktarını ekle
                }).ToList();
            }
            return snf; // Ürün listesini döner
        }

        public ActionResult Index6()
        {
            // Grafik 6 ana sayfasını döner
            return View();
        }

        public ActionResult Index7()
        {
            // Grafik 7 ana sayfasını döner
            return View();
        }
    }
}
