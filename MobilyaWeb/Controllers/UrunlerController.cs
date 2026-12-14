using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MobilyaWeb.Models;

namespace MobilyaWeb.Controllers
{
    public class UrunlerController : Controller
    {
        private readonly Context kole;

        public UrunlerController(Context context)
        {
            kole = context;
        }

        public async Task<IActionResult> Index()
        {
            var urunler = await kole.Urunler
                .AsNoTracking()
                .ToListAsync();

            return View(urunler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guncelle(int id, string? ad, string? aciklama, string? resimAdi, int? fiyat, int? stok)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(ad) || fiyat is null || stok is null)
            {
                return BadRequest("Geçerli bir ürün adı, fiyat ve stok girin.");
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
