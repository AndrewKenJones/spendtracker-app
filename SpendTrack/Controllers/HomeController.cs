using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SpendTrack.Models;

namespace SpendTrack.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly PurchasesDbContext _context;

        public HomeController(ILogger<HomeController> logger, PurchasesDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Purchases()
        {
            var allPurchases = _context.Purchases.ToList();
            var totalPurchases = allPurchases.Sum(x => x.Value);

            ViewBag.Purchases = totalPurchases;

            return View(allPurchases);
        }

        public IActionResult CrEdPurchases(int? id)
        {
            if(id !=null)
            {
                var purchaseInDb = _context.Purchases.SingleOrDefault(purchase => purchase.Id == id);
                return View(purchaseInDb);
            }
            return View();
        }

        public IActionResult DelPurchases(int id)
        {
            var purchaseInDb = _context.Purchases.SingleOrDefault(purchase => purchase.Id == id);
            _context.Purchases.Remove(purchaseInDb);
            _context.SaveChanges();
            return RedirectToAction("Purchases");
        }

        public IActionResult CrEdPurchaseForm(Spending model)
        {
            if(model.Id == 0)
            {
                _context.Purchases.Add(model);
            } else
            {
                _context.Purchases.Update(model);
            }

                _context.SaveChanges();
            
            return RedirectToAction("Purchases");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
