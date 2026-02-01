using MvcOnlineTicariOtomasyon.Models.Sınıflar;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    // Yetkilendirme için [Authorize] ile sınırlı bir controller
    [Authorize]
    public class CariPanelController : Controller
    {
        // Veritabanı bağlamı oluşturuluyor
        Context c = new Context();

        // Cari panel ana sayfasını gösteren GET metodu
        [HttpGet]
        public ActionResult Index()
        {
            // Oturumdan cari maili al
            var mail = (string)Session["CariMail"];

            // Kullanıcının aldığı mesajları al
            var degerler = c.mesajlars.Where(x => x.alici == mail).ToList();
            ViewBag.m = mail;

            // Kullanıcının ID'sini al
            var mailId = c.Carilers.Where(x => x.mail == mail).Select(y => y.id).FirstOrDefault();
            ViewBag.mid = mailId;

            // Kullanıcının toplam satış sayısını al
            var toplamSatis = c.SatisHarekets.Where(x => x.cariId == mailId).Count();
            ViewBag.toplamSatis = toplamSatis;

            // Kullanıcının toplam tutarını al
            var toplamTutar = c.SatisHarekets.Where(x => x.cariId == mailId).Sum(y => y.toplamTutar);
            ViewBag.toplamTutar = toplamTutar;

            // Kullanıcının toplam ürün sayısını al
            var toplamUrunSayisi = c.SatisHarekets.Where(x => x.cariId == mailId).Sum(y => (int?)y.adet) ?? 0;
            ViewBag.toplamUrunSayisi = toplamUrunSayisi;

            // Kullanıcının ad ve soyadını al
            var adSoyad = c.Carilers.Where(x => x.mail == mail).Select(y => y.ad + " " + y.soyad).FirstOrDefault();
            ViewBag.adSoyad = adSoyad;

            // Kullanıcının görselini al
            var gorsel = c.Carilers.Where(x => x.mail == mail).Select(y => y.gorsel).FirstOrDefault();
            ViewBag.gorsel = gorsel;

            // Kullanıcının mesleğini al
            var meslek = c.Carilers.Where(x => x.mail == mail).Select(y => y.meslek).FirstOrDefault();
            ViewBag.meslek = meslek;

            // Kullanıcının şehir bilgisini al
            var sehir = c.Carilers.Where(x => x.mail == mail).Select(y => y.sehir).FirstOrDefault();
            ViewBag.sehir = sehir;

            // Kullanıcının telefon numarasını al
            var telefonNo = c.Carilers.Where(x => x.mail == mail).Select(y => y.telefonNo).FirstOrDefault();
            ViewBag.telefonNo = telefonNo;

            // Ana sayfa görünümünü döndür
            return View(degerler);
        }

        // Cari bilgilerini güncelleyen POST metodu
        [HttpPost]
        public ActionResult Index(Cariler p)
        {
            // Cari kaydını bul
            var cari = c.Carilers.Find(p.id);
            cari.ad = p.ad;
            cari.soyad = p.soyad;
            cari.sehir = p.sehir;
            cari.sifre = p.sifre;

            // Değişiklikleri kaydet
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        // Kullanıcının siparişlerini gösteren metot
        [Authorize]
        public ActionResult Siparislerim()
        {
            // Oturumdan cari maili al
            var mail = (string)Session["CariMail"];
            var id = c.Carilers.Where(x => x.mail == mail.ToString()).Select(y => y.id).FirstOrDefault();
            var degerler = c.SatisHarekets.Where(x => x.cariId == id).ToList();
            return View(degerler);
        }

        // Gelen mesajları gösteren GET metodu
        [HttpGet]
        public ActionResult GelenMesajlar()
        {
            var mail = (string)Session["CariMail"];
            // Kullanıcının aldığı mesajları filtrele
            var mesajlar = c.mesajlars.Where(x => x.alici == mail && x.durum == "Gonderildi").ToList();
            var mesajlar1 = c.mesajlars.Where(x => x.gonderici == mail && x.durum == "Gonderildi").ToList();
            var mesajlar2 = c.mesajlars.Where(x => x.durum == "Taslak" && x.gonderici == mail).ToList();
            var mesajlar3 = c.mesajlars.Where(x => x.durum == "Cop" && x.gonderici == mail).ToList();

            // Mesaj sayısını hesapla ve ViewBag'e ata
            ViewBag.d1 = mesajlar.Count();
            ViewBag.d2 = mesajlar1.Count();
            ViewBag.d3 = mesajlar2.Count();
            ViewBag.d4 = mesajlar3.Count();

            return View(mesajlar);
        }

        // Giden mesajları gösteren GET metodu
        [HttpGet]
        public ActionResult GidenMesajlar()
        {
            var mail = (string)Session["CariMail"];
            // Kullanıcının gönderdiği mesajları filtrele
            var mesajlar = c.mesajlars.Where(x => x.alici == mail && x.durum == "Gonderildi").ToList();
            var mesajlar1 = c.mesajlars.Where(x => x.gonderici == mail && x.durum == "Gonderildi").ToList();
            var mesajlar2 = c.mesajlars.Where(x => x.durum == "Taslak" && x.gonderici == mail).ToList();
            var mesajlar3 = c.mesajlars.Where(x => x.durum == "Cop" && x.gonderici == mail).ToList();

            // Mesaj sayısını hesapla ve ViewBag'e ata
            ViewBag.d1 = mesajlar.Count();
            ViewBag.d2 = mesajlar1.Count();
            ViewBag.d3 = mesajlar2.Count();
            ViewBag.d4 = mesajlar3.Count();

            return View(mesajlar1);
        }

        // Mesajı çöp kutusuna taşıyan metot
        public ActionResult CopKutusunaTasi(int id)
        {
            var mesaj = c.mesajlars.Find(id);
            mesaj.durum = "Cop"; // Mesaj durumunu "Cop" olarak güncelle
            c.SaveChanges();
            return RedirectToAction("CopKutusu");
        }

        // Çöp kutusundaki mesajları gösteren GET metodu
        [HttpGet]
        public ActionResult CopKutusu()
        {
            var mail = (string)Session["CariMail"];
            // Kullanıcının mesajlarını filtrele
            var mesajlar = c.mesajlars.Where(x => x.alici == mail && x.durum == "Gonderildi").ToList();
            var mesajlar1 = c.mesajlars.Where(x => x.gonderici == mail && x.durum == "Gonderildi").ToList();
            var mesajlar2 = c.mesajlars.Where(x => x.durum == "Taslak" && x.gonderici == mail).ToList();
            var mesajlar3 = c.mesajlars.Where(x => x.durum == "Cop" && x.gonderici == mail).ToList();

            // Mesaj sayısını hesapla ve ViewBag'e ata
            ViewBag.d1 = mesajlar.Count();
            ViewBag.d2 = mesajlar1.Count();
            ViewBag.d3 = mesajlar2.Count();
            ViewBag.d4 = mesajlar3.Count();

            return View(mesajlar3);
        }

        // Taslak mesajları gösteren metot
        public ActionResult Taslak()
        {
            var mail = (string)Session["CariMail"];
            var mesajlar2 = c.mesajlars.Where(x => x.durum == "Taslak" && x.gonderici == mail).ToList();
            var mesajlar = c.mesajlars.Where(x => x.alici == mail && x.durum == "Gonderildi").ToList();
            var mesajlar1 = c.mesajlars.Where(x => x.gonderici == mail && x.durum == "Gonderildi").ToList();
            var mesajlar3 = c.mesajlars.Where(x => x.durum == "Cop" && x.gonderici == mail).ToList();

            // Mesaj sayısını hesapla ve ViewBag'e ata
            ViewBag.d1 = mesajlar.Count();
            ViewBag.d2 = mesajlar1.Count();
            ViewBag.d3 = mesajlar2.Count();
            ViewBag.d4 = mesajlar3.Count();

            return View(mesajlar2);
        }

        // Taslak mesajın detaylarını gösteren GET metodu
        [HttpGet]
        public ActionResult TaslakDetay(int id)
        {
            var mail = (string)Session["CariMail"];

            // Kullanıcının aldığı ve gönderdiği mesajları al
            var mesajlar = c.mesajlars.Where(x => x.alici == mail && x.durum == "Gonderildi").ToList();
            var mesajlar2 = c.mesajlars.Where(x => x.durum == "Taslak" && x.gonderici == mail).ToList();
            var mesajlar1 = c.mesajlars.Where(x => x.gonderici == mail && x.durum == "Gonderildi").ToList();
            var mesaj = c.mesajlars.Find(id);
            var mesajlar3 = c.mesajlars.Where(x => x.durum == "Cop" && x.gonderici == mail).ToList();

            // Mesaj sayısını hesapla ve ViewBag'e ata
            ViewBag.d1 = mesajlar.Count();
            ViewBag.d2 = mesajlar1.Count();
            ViewBag.d3 = mesajlar2.Count();
            ViewBag.d4 = mesajlar3.Count();

            // Taslak mesaj detay görünümünü döndür
            return View(mesaj);
        }

        // Taslak mesaj detayını güncelleyen POST metodu
        [HttpPost]
        public ActionResult TaslakDetay(string durum, mesajlar m)
        {
            var mail = (string)Session["CariMail"];
            // Mesaj durumunu belirle
            if (durum == "gonderici")
            {
                m.durum = "Gonderildi"; // Mesaj gönderildi olarak güncelleniyor
            }
            else
            {
                m.durum = "Taslak"; // Mesaj taslak olarak kalıyor
            }
            // Mesajı bul ve güncelle
            var mesaj = c.mesajlars.Find(m.mesajId);
            mesaj.konu = m.konu;
            mesaj.icerik = m.icerik;
            mesaj.durum = m.durum;
            c.SaveChanges(); // Değişiklikleri kaydet

            return RedirectToAction("Index");
        }

        // Mesaj detaylarını gösteren metot
        public ActionResult MesajDetay(int id)
        {
            var mail = (string)Session["CariMail"];
            var mesajlar = c.mesajlars.Where(x => x.alici == mail).ToList();
            var mesajlar1 = c.mesajlars.Where(x => x.gonderici == mail).ToList();
            var mesaj = c.mesajlars.Find(id);

            // Mesaj sayısını hesapla ve ViewBag'e ata
            ViewBag.d1 = mesajlar.Count();
            ViewBag.d2 = mesajlar1.Count();

            return View(mesaj);
        }

        // Yeni mesaj oluşturma sayfasını gösteren GET metodu
        [Authorize]
        [HttpGet]
        public ActionResult YeniMesaj()
        {
            var mail = (string)Session["CariMail"];
            // Kullanıcının aldığı ve gönderdiği mesajları al
            var mesajlar = c.mesajlars.Where(x => x.alici == mail).ToList();
            var mesajlar1 = c.mesajlars.Where(x => x.gonderici == mail).ToList();
            var mesajlar2 = c.mesajlars.Where(x => x.durum == "Taslak" && x.gonderici == mail).ToList();

            // Mesaj sayısını hesapla ve ViewBag'e ata
            ViewBag.d1 = mesajlar.Count();
            ViewBag.d2 = mesajlar1.Count();
            ViewBag.d3 = mesajlar2.Count();

            return View();
        }

        // Mesaj silme metodu
        public ActionResult MesajSil(int id)
        {
            var mesaj = c.mesajlars.Find(id);
            c.mesajlars.Remove(mesaj); // Mesajı veritabanından sil
            c.SaveChanges();

            return RedirectToAction("GelenMesajlar");
        }

        // Yeni mesaj gönderme POST metodu
        [HttpPost]
        public ActionResult YeniMesaj(mesajlar m, string durum)
        {
            var mail = (string)Session["CariMail"];
            // Mesaj durumunu belirle
            if (durum == "gonderici")
            {
                m.durum = "Gonderildi"; // Mesaj gönderildi olarak ayarlanıyor
            }
            else
            {
                m.durum = "Taslak"; // Mesaj taslak olarak kaydediliyor
            }
            m.tarih = DateTime.Parse(DateTime.Now.ToShortDateString()); // Mesaj tarihini ayarla
            m.gonderici = mail; // Göndericiyi ayarla
            c.mesajlars.Add(m); // Yeni mesajı ekle
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("GidenMesajlar");
        }

        // Kargo takip sayfasını gösteren metot
        public ActionResult KargoTakip(string p)
        {
            var k = from x in c.KargoDetays select x; // Tüm kargo detaylarını al
            k = k.Where(y => y.takipKodu.Contains(p)); // Takip koduna göre filtrele
            return View(k.ToList());
        }

        // Cari kargo takibi için metot
        public ActionResult CariKargoTakip(string id)
        {
            var degerler = c.KargoTakips.Where(x => x.takipKodu == id).ToList(); // Takip koduna göre kargo bilgilerini al
            return View(degerler);
        }

        // Çıkış yapma metodu
        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut(); // Kullanıcıyı oturumdan çıkar
            Session.Abandon(); // Tüm oturum verilerini sil
            return RedirectToAction("Index", "Login"); // Giriş sayfasına yönlendir
        }

        // Partial view için ilk kısım
        public PartialViewResult Partial1()
        {
            var mail = (string)Session["CariMail"];
            var id = c.Carilers.Where(x => x.mail == mail).Select(y => y.id).FirstOrDefault();
            var cariBul = c.Carilers.Find(id); // Cari bilgileri bul
            return PartialView("Partial1", cariBul); // Partial view'i döndür
        }

        // Partial view için ikinci kısım
        public PartialViewResult Partial2()
        {
            var veriler = c.mesajlars.Where(x => x.gonderici == "admin").ToList(); // Admin tarafından gönderilen mesajları al
            return PartialView(veriler); // Partial view'i döndür
        }

        // Cari bilgilerini güncelleyen metot
        public ActionResult CariBilgiGuncelle(Cariler p)
        {
            var cari = c.Carilers.Find(p.id);
            cari.ad = p.ad;
            cari.soyad = p.soyad;
            cari.mail = p.mail;
            cari.sifre = p.sifre;
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Ana sayfaya yönlendir
        }
    }
}
