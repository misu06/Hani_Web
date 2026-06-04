using Microsoft.AspNetCore.Mvc;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using MovieExplorer.Models;

namespace MovieExplorer.Controllers
{
    public class HomeController : Controller
    {
        // Define a mapping class to only map specific columns
        public sealed class MovieMap : ClassMap<Movie>
        {
            public MovieMap()
            {
                Map(m => m.index).Name("index");
                Map(m => m.budget).Name("budget");
                Map(m => m.genres).Name("genres");
                Map(m => m.homepage).Name("homepage");
                Map(m => m.id).Name("id");
                Map(m => m.keywords).Name("keywords");
                Map(m => m.original_language).Name("original_language");
                Map(m => m.original_title).Name("original_title");
                Map(m => m.overview).Name("overview");
                Map(m => m.popularity).Name("popularity");
                Map(m => m.release_date).Name("release_date");
                Map(m => m.revenue).Name("revenue");
                Map(m => m.runtime).Name("runtime");
                Map(m => m.status).Name("status");
                Map(m => m.tagline).Name("tagline");
                Map(m => m.title).Name("title");
                Map(m => m.vote_average).Name("vote_average");
                Map(m => m.vote_count).Name("vote_count");
                Map(m => m.cast).Name("cast");
                Map(m => m.director).Name("director");
            }
        }

        private List<Movie> GetMovies()
        {
            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "data",
                "movie_dataset.csv");

            using var reader = new StreamReader(path);

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                BadDataFound = null,
                MissingFieldFound = null,
                HeaderValidated = null,
                DetectColumnCountChanges = false,
                IgnoreBlankLines = true,
                TrimOptions = TrimOptions.Trim
            };

            using var csv = new CsvReader(reader, config);
            csv.Context.RegisterClassMap<MovieMap>();

            return csv.GetRecords<Movie>().ToList();
        }

        public IActionResult Index()
        {
            var movies = GetMovies();

            ViewBag.TotalMovies = movies.Count;

            ViewBag.AverageRating = movies.Any(m => m.vote_average.HasValue)
                ? Math.Round(movies.Where(m => m.vote_average.HasValue)
                                   .Average(m => m.vote_average.Value), 2)
                : 0;

            ViewBag.TotalRevenue = movies.Sum(m => m.revenue ?? 0)
                                        .ToString("C0");

            ViewBag.AverageRuntime = movies.Any(m => m.runtime.HasValue)
                ? Math.Round(movies.Where(m => m.runtime.HasValue)
                                   .Average(m => m.runtime.Value), 0)
                : 0;

            return View();
        }

        public IActionResult Dataset()
        {
            var movies = GetMovies();
            return View(movies);
        }

        public IActionResult Search(string keyword, string genre, string director, double? minRating)
        {
            var movies = GetMovies();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                movies = movies.Where(m =>
                    (!string.IsNullOrEmpty(m.title) &&
                     m.title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    ||
                    (!string.IsNullOrEmpty(m.original_title) &&
                     m.original_title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    ||
                    (!string.IsNullOrEmpty(m.overview) &&
                     m.overview.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    ||
                    (!string.IsNullOrEmpty(m.cast) &&
                     m.cast.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                movies = movies.Where(m =>
                    !string.IsNullOrEmpty(m.genres) &&
                    m.genres.Contains(genre, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(director))
            {
                movies = movies.Where(m =>
                    !string.IsNullOrEmpty(m.director) &&
                    m.director.Contains(director, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (minRating.HasValue)
            {
                movies = movies.Where(m =>
                    m.vote_average.HasValue &&
                    m.vote_average.Value >= minRating.Value)
                    .ToList();
            }

            return View(movies);
        }

        public IActionResult MovieDetails(long id)
        {
            var movies = GetMovies();
            var movie = movies.FirstOrDefault(m => m.id == id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        public IActionResult TopRated()
        {
            var movies = GetMovies();

            var topRated = movies
                .OrderByDescending(m => m.vote_average ?? 0)
                .Take(20)
                .ToList();

            return View(topRated);
        }
        public IActionResult HighestGrossing()
        {
            var movies = GetMovies();

            var highestGrossing = movies
                .OrderByDescending(m => m.revenue ?? 0)
                .Take(20)
                .ToList();

            return View(highestGrossing);
        }

        public IActionResult About()
        {
            return View();
        }
    }
}