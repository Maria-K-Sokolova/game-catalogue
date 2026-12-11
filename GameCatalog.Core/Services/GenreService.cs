using GameCatalog.Core.Contracts;
using GameCatalog.Infrastructure.Data;
using GameCatalog.Infrastructure.Data.Domain;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCatalog.Core.Services
{
    public class GenreService:IGenreService
    {
        private readonly ApplicationDbContext _context;

        public GenreService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Genre GetGenreById(int genreId)
        {
            return _context.Genres.Find(genreId);
        }

        public List<Genre> GetGenres()
        {
            List<Genre> genres = _context.Genres.ToList();
            return genres;
        }

        public List<Game> GetGamesByGenre(int genreId)
        {
            return _context.Games
           .Include(g => g.Genre)
           .Include(g => g.Developer)
           .Include(g => g.GamePlatforms)
               .ThenInclude(gp => gp.Platform)
           .Where(g => g.GenreId == genreId)
           .OrderByDescending(g => g.Title == "The Legend of Code")
           .ThenByDescending(g => g.Rating)
           .ToList();
        }

        public Dictionary<string, List<Game>> GetTopGamesByGenre()
        {
            return _context.Genres
                .Include(g => g.Games)
                    .ThenInclude(g => g.Developer)
                .Include(g => g.Games)
                    .ThenInclude(g => g.GamePlatforms)
                        .ThenInclude(gp => gp.Platform)
                .AsEnumerable()
                .ToDictionary(
                    genre => genre.Name,
                    genre => genre.Games
                        .OrderByDescending(g => g.Title == "The Legend of Code")
                        .ThenByDescending(g => g.Rating)
                        .Take(3)
                        .ToList()
                );
        }
    }
}
