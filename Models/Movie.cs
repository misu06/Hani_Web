namespace MovieExplorer.Models
{
    public class Movie
    {
        public int index { get; set; }
        public long? budget { get; set; }        // Nullable
        public string? genres { get; set; }
        public string? homepage { get; set; }
        public long? id { get; set; }            // Nullable
        public string? keywords { get; set; }
        public string? original_language { get; set; }
        public string? original_title { get; set; }
        public string? overview { get; set; }
        public double? popularity { get; set; }   // Nullable
        public string? release_date { get; set; }
        public long? revenue { get; set; }        // Nullable
        public int? runtime { get; set; }         // Nullable
        public string? status { get; set; }
        public string? tagline { get; set; }
        public string? title { get; set; }
        public double? vote_average { get; set; }  // Nullable
        public long? vote_count { get; set; }      // Nullable
        public string? cast { get; set; }
        public string? director { get; set; }
    }
}