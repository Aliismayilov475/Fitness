
using System.Diagnostics;
using System.Threading.Tasks;
using Fitness.Contexts;
using Fitness.ViewModels.ProductViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fitness.Contexts;
using Fitness.Models;
using Fitness.ViewModels.ProductViewModels;

namespace MPA201_Simulation.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Select(product => new ProductGetVM()
            {

                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CategoryName = product.Category.Name,
                //ImagePath = product.ImagePath,
                

            }).ToListAsync();
            return View(products);
        }

    }
}
