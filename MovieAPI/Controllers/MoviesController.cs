using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Models;

namespace MovieAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IDbConnection _db;

    // Constructor
    public MoviesController(IDbConnection db)
    {
        _db = db;
    }

    // GET /api/movies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Movie>>> GetAllMovies()
    {
        var sql = @"SELECT m.*,
                           (SELECT AVG(CAST(r.Rating AS float))
                            FROM CriticReview r
                            WHERE r.MovieId = m.Id AND r.IsPublished = 1) AS AverageScore,
                           g.*, a.*
                    FROM Movie m
                    INNER JOIN Genre g ON m.GenreId = g.Id
                    INNER JOIN AudienceRating a ON m.AudienceRatingId = a.Id";

        // Fetch all movies from database. <Table 1, Table 2, Table 3, Output>
        var movies = await _db.QueryAsync<Movie, Genre, AudienceRating, Movie>(
            sql,
            (movie, genre, rating) =>
            {
                movie.Genre = genre;
                movie.AudienceRating = rating;
                return movie;
            });

        return Ok(movies);
    }

    // GET /api/movies/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Movie>> GetMovieById(int id)
    {
        var movieSql = @"SELECT m.*,
                                (SELECT AVG(CAST(r.Rating AS float))
                                 FROM CriticReview r
                                 WHERE r.MovieId = m.Id AND r.IsPublished = 1) AS AverageScore,
                                g.*, a.*
                         FROM Movie m
                         INNER JOIN Genre g ON m.GenreId = g.Id
                         INNER JOIN AudienceRating a ON m.AudienceRatingId = a.Id
                         WHERE m.Id = @Id";

        var movies = await _db.QueryAsync<Movie, Genre, AudienceRating, Movie>(
            movieSql,
            (movie, genre, rating) =>
            {
                movie.Genre = genre;
                movie.AudienceRating = rating;
                return movie;
            },
            param: new { Id = id });

        var result = movies.FirstOrDefault();
        if (result == null)
        {
            return NotFound();
        }

        // published reviews only, joined to UserSnapshot to get the critic's name
        var reviewSql = @"SELECT r.Id, r.MovieId, r.Description, r.Rating, r.CreatedDate,
                                 u.Name AS CreatedByName
                          FROM CriticReview r
                          INNER JOIN UserSnapshot u ON r.CreatedBy = u.UserId
                          WHERE r.MovieId = @Id AND r.IsPublished = 1
                          ORDER BY r.CreatedDate DESC";

        var reviews = await _db.QueryAsync<CriticReview>(reviewSql, new { Id = id });
        result.Reviews = reviews.ToList();

        return Ok(result);
    }
}
