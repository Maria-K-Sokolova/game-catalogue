using GameCatalog.Core.Contracts;
using GameCatalog.Infrastructure.Data;
using GameCatalog.Infrastructure.Data.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCatalog.Core.Services
{
    public class PlatformService : IPlatformService
    {
        private readonly ApplicationDbContext _context;

        public PlatformService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Platform> GetPlatforms()
        {
            List<Platform> platforms = _context.Platforms.ToList();
            return platforms;
        }

        public Platform GetPlatformById(int platformId)
        {
            return _context.Platforms.Find(platformId);
        }

        public List<Game> GetGamesByPlatform(int platformId)
        {
            return _context.Games
                .Include(g => g.Genre)
                .Include(g => g.Developer)
                .Include(g => g.GamePlatforms)
                    .ThenInclude(gp => gp.Platform)
                .Where(g => g.GamePlatforms
                    .Any(gp => gp.PlatformId == platformId))
                .OrderByDescending(g => g.Title == "The Legend of Code")
                .ThenBy(g => g.Title)
                .ToList();
        }

        public List<Game> GetRecentPcGames()
        {
            int targetYear = DateTime.Now.Year - 5;

            return _context.Games
                .Include(g => g.Genre)
                .Include(g => g.Developer)
                .Include(g => g.GamePlatforms)
                    .ThenInclude(gp => gp.Platform)
                .Where(g =>
                    g.ReleaseYear >= targetYear &&
                    g.GamePlatforms.Any(gp =>
                        gp.Platform.Name == "PC"))
                .OrderByDescending(g => g.Title == "The Legend of Code")
                .ThenByDescending(g => g.Rating)
                .ToList();
        }
    }
}
