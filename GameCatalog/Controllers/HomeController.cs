using GameCatalog.Core.Contracts;
using GameCatalog.Core.Services;
using GameCatalog.Infrastructure.Data.Domain;
using GameCatalog.Models;
using GameCatalog.Models.Game;
using GameCatalog.Models.Home;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GameCatalog.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IGameService _gameService;

        public HomeController(ILogger<HomeController> logger, IGameService gameService)
        {
            _logger = logger;
            _gameService = gameService;
        }

        public IActionResult Index()
        {
            HomeIndexVM model = new HomeIndexVM();

            model.TopRatedGames =
                _gameService.GetTopRatedGames()
                .Take(5)
                .Select(MapGame)
                .ToList();

            model.RecentPcGames =
                _gameService.GetRecentPcGames()
                .Take(5)
                .Select(MapGame)
                .ToList();

            model.KidsGames =
                _gameService.GetGamesForKidsGroupedByGenre()
                .SelectMany(x => x.Value)
                .Take(5)
                .Select(MapGame)
                .ToList();

            model.TopGamesByGenre =
                _gameService.GetTop3GamesByGenre()
                .ToDictionary(
                    x => x.Key,
                    x => x.Value.Select(MapGame).ToList());

            try
            {
                model.FeaturedGame =
                            model.TopRatedGames.First();
            }
            catch (Exception ex) 
            { 
                return this.RedirectToAction("EmptyDb");
            }
        
            return View(model);
        }
        private static GameIndexVM MapGame(Game game)
        {
            return new GameIndexVM
            {
                Id = game.Id,
                Title = game.Title,
                Genre = game.Genre.Name,
                Developer = game.Developer.Name,

                Platforms = string.Join(", ",
                    game.GamePlatforms
                        .Select(gp => gp.Platform.Name)),

                Picture = game.Picture,
                ReleaseYear = game.ReleaseYear,
                Pegi = game.Pegi,
                Rating = game.Rating
            };
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult EmptyDb()
        {
            return View();
        }
    }
}
