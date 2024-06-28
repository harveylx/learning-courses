using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vidly.Models;

namespace Vidly.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IdentityModels.ApplicationDbContext _context;

        public MoviesController(IdentityModels.ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ViewResult Index()
        {
            var movies = _context.Movies.Include(x => x.Genre);
            return View(movies);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var movie = _context.Movies.Include(x => x.Genre).SingleOrDefault(x => x.Id == id);

            if (movie is null)
            {
                return NotFound();
            }

            return View(movie);
        }
    }
}