using MovieExplorer.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Diagnostics;

namespace MovieExplorer.Services
{
    public class MovieService
    {
        public List<Movie> GetMovies()
        {
            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "data",
                "tmdb_5000_movies.csv");

            using var reader = new StreamReader(path);

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                BadDataFound = args =>
                {
                    // Correct properties for BadDataFoundArgs
                    Debug.WriteLine($"Bad data found: {args.Field}");
                },
                MissingFieldFound = null,
                HeaderValidated = null
            };

            using var csv = new CsvReader(reader, config);

            return csv.GetRecords<Movie>().ToList();
        }
    }
}