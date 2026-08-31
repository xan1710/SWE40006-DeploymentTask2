using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Home page was requested.");

            var movies = new List<Movie>
            {
                new Movie { Id = 1, Title = "Dune: Part Two", Genre = "Action/Sci-Fi", DurationMinutes = 166, TicketPrice = 24.00m, ImageUrl = "/images/dune-p2.jpg", Description = "Paul Atreides unites with Chani and the Fremen while on a warpath of revenge against the conspirators who destroyed his family." },
                new Movie { Id = 2, Title = "Oppenheimer", Genre = "Biography/Drama", DurationMinutes = 180, TicketPrice = 22.50m, ImageUrl = "/images/oppenheimer.jpg", Description = "The story of American scientist J. Robert Oppenheimer and his role in the development of the atomic bomb." },
                new Movie { Id = 3, Title = "The Batman", Genre = "Action/Crime", DurationMinutes = 176, TicketPrice = 21.00m, ImageUrl = "/images/batman.jpg", Description = "When a sadistic serial killer begins murdering key political figures in Gotham, Batman is forced to investigate the city's hidden corruption." },
                new Movie { Id = 4, Title = "Spider-Man: Brand New Day", Genre = "Action/Adventure", DurationMinutes = 145, TicketPrice = 20.00m, ImageUrl = "/images/spdman-bnd.jpg", Description = "Peter Parker wakes up to a world where his secret identity is safe, but he must face new villains and challenges in a brand new day." },
                new Movie { Id = 5, Title = "The Return (The Odyssey)", Genre = "Historical/Epic", DurationMinutes = 172, TicketPrice = 21.50m, ImageUrl = "/images/theodyssey.jpeg", Description = "After the Trojan War, Odysseus embarks on a perilous 10-year journey to return home to Ithaca and his beloved wife, Penelope." },
                new Movie { Id = 6, Title = "Avatar: The Way of Water", Genre = "Sci-Fi/Adventure", DurationMinutes = 192, TicketPrice = 25.00m, ImageUrl = "/images/avatartwow.jpg", Description = "Jake Sully lives with his newfound family formed on the extrasolar moon Pandora." }
            };

            return View(movies);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
            _logger.LogInformation("About Us page was requested.");

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
