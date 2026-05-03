
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/Film")]
public class FilmController : Controller
{
    private static readonly List<Film> films = new List<Film>
    {
        new Film
        {
            Judul = "Inception",
            Sutradara = "Christopher Nolan",
            Tahun = "2010",
            Genre = "Sci-Fi",
            Rating = "9.0"
        },

        new Film
        {
            Judul = "Interstellar",
            Sutradara = "Christopher Nolan",
            Tahun = "2014",
            Genre = "Sci-Fi",
            Rating = "8.7"
        },

        new Film
        {
            Judul = "Parasite",
            Sutradara = "Bong Joon-ho",
            Tahun = "2019",
            Genre = "Thriller",
            Rating = "8.6"
        }
    };

    [HttpGet]
    public IEnumerable<Film> GetFilms()
    {
        return films;
    }

    [HttpGet("{id}")]
    public Film GetFilm(int id)
    {
        if (id < 0 || id >= films.Count)
        {
            return null;
        }
        return films[id];
    }

    [HttpPost]
    public void PostFilm([FromBody] Film film)
    {
        films.Add(film);
    }

    [HttpDelete("{id}")]
    public void DeleteFilm(int id)
    {
        films.RemoveAt(id);
    }
}
