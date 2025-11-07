using Microsoft.AspNetCore.Mvc;
using Super_Market.Web.Models;
using System.Linq;

namespace Super_Market.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly SaksoftSuperMarketContext _context;

        public HomeController(SaksoftSuperMarketContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalProducts = _context.Products.Count();
            ViewBag.TotalCategories = _context.Categories.Count();
            ViewBag.TotalSuppliers = _context.Suppliers.Count();
            ViewBag.TotalCustomers = _context.Customers.Count();
            ViewBag.TotalOrders = _context.Orders.Count();

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
