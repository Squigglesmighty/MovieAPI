namespace MovieAPI.Models;

public class CriticReview
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateTime CreatedDate { get; set; }

    // the critic's name from the UserSnapshot table
    public string CreatedByName { get; set; } = string.Empty;
}
