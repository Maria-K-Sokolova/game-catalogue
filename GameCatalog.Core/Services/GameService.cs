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
    public class GameService : IGameService
    {
        private readonly ApplicationDbContext _context;

        public GameService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Game> GetGames()
        {
            return BuildGameQuery()
                .ToList();
        }

        public Game GetGameById(int gameId)
        {
            return BuildGameQuery()
                .FirstOrDefault(g => g.Id == gameId);
        }

        public List<Game> GetSortedGames(
            params GameSorting[] sortingCriteria)
        {
            IQueryable<Game> query = BuildGameQuery();

            IOrderedQueryable<Game>? orderedQuery = query
                .OrderByDescending(g =>
                    g.Title == "The Legend of Code");

            foreach (var criteria in sortingCriteria)
            {
                orderedQuery = criteria switch
                {
                    GameSorting.Title =>
                        orderedQuery.ThenBy(g => g.Title),

                    GameSorting.ReleaseYear =>
                        orderedQuery.ThenByDescending(g => g.ReleaseYear),

                    GameSorting.Genre =>
                        orderedQuery.ThenBy(g => g.Genre.Name),

                    GameSorting.Rating =>
                        orderedQuery.ThenByDescending(g => g.Rating),

                    GameSorting.Developer =>
                        orderedQuery.ThenBy(g => g.Developer.Name),

                    _ => orderedQuery
                };
            }

            return orderedQuery.ToList();
        }

        public List<Game> GetTopRatedGames()
        {
            return BuildGameQuery()
                .Where(g => g.Rating > 8.5m)
                .OrderByDescending(g =>
                    g.Title == "The Legend of Code")
                .ThenByDescending(g => g.ReleaseYear)
                .ToList();
        }

        public Dictionary<string, List<Game>>
            GetGamesForKidsGroupedByGenre()
        {
            return BuildGameQuery()
                .Where(g => g.Pegi < 12)
                .AsEnumerable()
                .GroupBy(g => g.Genre.Name)
                .ToDictionary(
                    g => g.Key,
                    g => g
                        .OrderByDescending(x =>
                            x.Title == "The Legend of Code")
                        .ThenByDescending(x => x.Rating)
                        .ToList()
                );
        }
        public List<Game> GetRecentPcGames()
        {
            int year = DateTime.Now.Year - 5;

            return BuildGameQuery()
                .Where(g =>
                    g.ReleaseYear >= year &&
                    g.GamePlatforms.Any(p => p.Platform.Name == "PC"))
                .OrderByDescending(g =>
                    g.Title == "The Legend of Code")
                .ThenByDescending(g => g.Rating)
                .ToList();
        }
        public Dictionary<string, List<Game>> GetTop3GamesByGenre()
        {
            return BuildGameQuery()
                .AsEnumerable()
                .GroupBy(g => g.Genre.Name)
                .ToDictionary(
                    g => g.Key,
                    g => g
                        .OrderByDescending(x =>
                            x.Title == "The Legend of Code")
                        .ThenByDescending(x => x.Rating)
                        .Take(3)
                        .ToList());
        }

        public bool Create(
           string title,
           int genreId,
           string developerName,
           List<int> selectedPlatformIds,
           string picture,
           int releaseYear,
           int pegi,
           decimal rating)
        {
            var developer = _context.Developers
                .FirstOrDefault(d => d.Name == developerName);

            if (developer == null)
            {
                developer = new Developer
                {
                    Name = developerName
                };

                _context.Developers.Add(developer);
                _context.SaveChanges();
            }

            var game = new Game
            {
                Title = title,
                GenreId = genreId,
                DeveloperId = developer.Id,
                Picture = picture,
                ReleaseYear = releaseYear,
                Pegi = pegi,
                Rating = rating
            };

            foreach (var platformId in selectedPlatformIds)
            {
                game.GamePlatforms.Add(new GamePlatform
                {
                    PlatformId = platformId
                });
            }

            _context.Games.Add(game);

            return _context.SaveChanges() > 0;
        }

        public bool Update(int id,
          string title,
          int genreId,
          string developerName,
          List<int> selectedPlatformIds,
          string picture,
          int releaseYear,
          int pegi,
          decimal rating)
        {
            var game = GetGameById(id);
            if (game == default(Game))
            {
                return false;
            }

            var developer = _context.Developers
                .FirstOrDefault(d => d.Name == developerName);

            if (developer == null)
            {
                developer = new Developer
                {
                    Name = developerName
                };

                _context.Developers.Add(developer);
                _context.SaveChanges();
            }

            game.Title = title;
            game.GenreId = genreId;
            game.DeveloperId = developer.Id;
            game.Picture = picture;
            game.ReleaseYear = releaseYear;
            game.Pegi = pegi;
            game.Rating = rating;

            _context.GamePlatforms.RemoveRange(game.GamePlatforms);

            game.GamePlatforms.Clear();

            foreach (var platformId in selectedPlatformIds)
            {
                game.GamePlatforms.Add(new GamePlatform
                {
                    GameId = game.Id,
                    PlatformId = platformId
                });
            }

            _context.Update(game);
            return _context.SaveChanges() != 0;
        }

        public bool RemoveById(int gameId)
        {
            var game = GetGameById(gameId);
            if (game == default(Game))
            {
                return false;
            }
            _context.Remove(game);
            return _context.SaveChanges() != 0;
        }

        private IQueryable<Game> BuildGameQuery()
        {
            return _context.Games
                .Include(g => g.Genre)
                .Include(g => g.Developer)
                .Include(g => g.GamePlatforms)
                    .ThenInclude(gp => gp.Platform);
        }
    }
}
