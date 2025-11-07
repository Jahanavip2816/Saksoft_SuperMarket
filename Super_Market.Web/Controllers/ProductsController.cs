using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Super_Market.Web.Models;

namespace Super_Market.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly SaksoftSuperMarketContext _context;

        public ProductsController(SaksoftSuperMarketContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }
    }
}

//        public async Task<IActionResult> Index()
//        {
//            var saksoftSuperMarketContext = _context.Products.Include(p => p.Category).Include(p => p.Supplier);
//            return View(await saksoftSuperMarketContext.ToListAsync());
//        }

//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var product = await _context.Products
//                .Include(p => p.Category)
//                .Include(p => p.Supplier)
//                .FirstOrDefaultAsync(m => m.ProductId == id);
//            if (product == null)
//            {
//                return NotFound();
//            }

//            return View(product);
//        }
//    }
//}

