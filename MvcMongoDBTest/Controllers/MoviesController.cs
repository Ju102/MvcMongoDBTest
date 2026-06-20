using Microsoft.AspNetCore.Mvc;
using MvcMongoDBTest.Models;
using MvcMongoDBTest.Repositories;
using System.Threading.Tasks;

namespace MvcMongoDBTest.Controllers
{
    public class MoviesController : Controller
    {
        private readonly RepositoryMovies repo;

        public MoviesController(RepositoryMovies repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            int moviesPerPage = 9;

            var (movies, total) = await this.repo.SearchMoviesAsync(buscar, pagina, moviesPerPage);

            int totalPages = (int)Math.Ceiling((double)total / moviesPerPage);

            ViewBag.BusquedaActual = buscar;
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPages;
            ViewBag.TotalResultados = total;

            return View(movies);
        }

        public async Task<IActionResult> Details(string id)
        {
            Movie movie = await this.repo.GetMovieByIdAsync(id);

            return View(movie);
        }
    }
}
