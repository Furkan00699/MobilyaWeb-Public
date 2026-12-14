using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MobilyaWeb.Models;
using System.Globalization;

namespace MobilyaWeb.Controllers
{
    public class UrunlerController : Controller
    {
        private readonly Context kole;

        public UrunlerController(Context context)
        {
            kole = context;
        }

        public async Task<IActionResult> Index(string? arama)
        {
            var metin = arama?.Trim() ?? ""; //  boşlukları siler.
            var sorgu = kole.Urunler.AsNoTracking(); // Ürünleri listelemek için sorguyu hazırlar ve değişiklik takibini kapatır.

            if (metin.Length > 0) // Arama kutusuna bir şey yazılmışsa bu bloğa girer.
            {
                sorgu = sorgu.Where(urun => urun.Ad.Contains(metin)); // Adının içinde aranan metin geçen ürünleri seçer.
            } 

            var urunler = await sorgu.ToListAsync(); // Sorguyu MySQL'de çalıştırır ve sonuçları listeye alır.
            var turkce = CultureInfo.GetCultureInfo("tr-TR"); // Küçük harfe dönüştürürken Türkçe kurallarının kullanılmasını sağlar.
            var hamMdfGorunsun = "Ham mdf".ToLower(turkce).Contains(metin.ToLower(turkce)); // Sabit Ham mdf kartı aramayla eşleşiyor mu diye bakar.

            ViewData["Arama"] = metin; // Sayfa açıldığında arama kutusunda yazılan metni tekrar gösterir.
            ViewData["HamMdfGorunsun"] = hamMdfGorunsun; // Sabit Ham mdf kartı gösterilsin mi, bu bilgiyi sayfaya verir.
            ViewData["AramaSonucYok"] = metin.Length > 0 && urunler.Count == 0 && !hamMdfGorunsun; // Arama yapıldıysa ve hiçbir kart eşleşmediyse sonuç yok mesajını gösterir.

            return View(urunler); 
        } 

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(
            int id, string? ad, string? aciklama, string? resimAdi,
            int? fiyat, int? stok)
        {
            var hataMesaji = "Geçerli bir ürün adı, fiyat ve stok girin.";

            if (!ModelState.IsValid)
            {
                return BadRequest(hataMesaji);
            }

            if (string.IsNullOrWhiteSpace(ad))
            {
                return BadRequest(hataMesaji);
            }

            if (fiyat == null || stok == null)
            {
                return BadRequest(hataMesaji);
            }

            var urun = kole.Urunler.Find(id);
            if (urun is null)
            {
                return NotFound();
            }

            urun.Ad = ad.Trim();
            urun.Aciklama = aciklama ?? "";
            urun.ResimAdi = resimAdi;
            urun.Fiyat = fiyat.Value;
            urun.Stok = stok.Value;
            kole.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Sil(int id)
        {
            var urun = kole.Urunler.Find(id);

            if (urun != null)
            {
                kole.Urunler.Remove(urun);
                kole.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
