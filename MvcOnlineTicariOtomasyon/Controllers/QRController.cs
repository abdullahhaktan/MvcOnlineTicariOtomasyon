using QRCoder; // QR kodu oluşturmak için gerekli kütüphane
using System;
using System.Drawing; // Grafik işlemleri için gerekli kütüphane
using System.Drawing.Imaging; // Görsel formatları için gerekli kütüphane
using System.IO; // Giriş/Çıkış işlemleri için gerekli kütüphane
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    public class QRController : Controller
    {
        // GET: QR
        public ActionResult Index()
        {
            return View(); // QR kodu oluşturma formunu gösteren view
        }

        // POST: QR kodu oluşturma işlemi
        [HttpPost]
        public ActionResult Index(string kod)
        {
            // QR kodu için bellek akışı oluşturuluyor
            using (MemoryStream ms = new MemoryStream())
            {
                QRCodeGenerator kodUret = new QRCodeGenerator(); // QR kodu oluşturucu nesne
                // Verilen 'kod' için QR kodu üretiyoruz, hata düzeltme seviyesi 'Q'
                QRCodeGenerator.QRCode karekod = kodUret.CreateQrCode(kod, QRCodeGenerator.ECCLevel.Q);

                // QR kodunu Bitmap formatında alıyoruz
                using (Bitmap resim = karekod.GetGraphic(10))
                {
                    // QR kodunu bellek akışına PNG formatında kaydediyoruz
                    resim.Save(ms, ImageFormat.Png);
                    // Kaydedilen resim verisi Base64 formatında encode ediliyor ve ViewBag'e ekleniyor
                    ViewBag.karekodImage = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }

            return View(); // Form sayfasını geri döndürüyoruz
        }
    }
}
