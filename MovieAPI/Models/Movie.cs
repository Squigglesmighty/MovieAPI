using System.Text.Json.Serialization;

namespace MovieAPI.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Synopsis { get; set; }
    public int Runtime { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string? ImageUrl { get; set; }

    // average rating of published reviews, null when there are none
    public double? AverageScore { get; set; }
    public int GenreId { get; set; }
    public int AudienceRatingId { get; set; }
    public Genre? Genre { get; set; }
    public AudienceRating? AudienceRating { get; set; }

    // only filled in by GET /api/movies/{id}, left out of the JSON when null
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<CriticReview>? Reviews { get; set; }
}
