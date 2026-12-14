using Microsoft.AspNetCore.Mvc;
using MobilyaWeb.Models;

namespace MobilyaWeb.Controllers
{
    public class EkleController : Controller
    {
        private readonly Context kole;

        public EkleController(Context context)
        {
            kole = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Urunler urun)
        {
            kole.Urunler.Add(urun);
            kole.SaveChanges();

            return RedirectToAction(nameof(UrunlerController.Index), "Urunler");
        }
    }
}
