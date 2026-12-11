using GameCatalog.Core;
using GameCatalog.Core.Contracts;
using GameCatalog.Infrastructure.Data.Domain;
using GameCatalog.Models.Game;
using GameCatalog.Models.Genre;
using GameCatalog.Models.Platform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameCatalog.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class GameController : Controller
    {
        private readonly IGameService _gameService;
        private readonly IGenreService _genreService;
        private readonly IPlatformService _platformService;

        public GameController(IGameService gameService, IGenreService genreService, IPlatformService platformService)
        {
            _gameService = gameService;
            _genreService = genreService;
            _platformService = platformService;
        }

        // GET: GameController
        [AllowAnonymous]
        public IActionResult Index(
    GameSorting? primarySort,
    GameSorting? secondarySort,
    string? filter)
        {
            IEnumerable<Game> games;

            switch (filter)
            {
                case "TopRated":
                    games = _gameService.GetTopRatedGames();
                    break;

                case "RecentPc":
                    games = _gameService.GetRecentPcGames();
                    break;

                case "Kids":
                    games = _gameService
                        .GetGamesForKidsGroupedByGenre()
                        .SelectMany(x => x.Value);
                    break;

                default:
                    games = _gameService.GetSortedGames(
                        primarySort ?? GameSorting.Title,
                        secondarySort ?? GameSorting.Rating);
                    break;
            }

            var model = new GameCatalogVM
            {
                PrimarySort = primarySort,
                SecondarySort = secondarySort,
                Filter = filter,

                Games = games
                    .Select(MapGame)
                    .ToList()
            };

            return View(model);
        }

        // GET: GameController/Details/5
        [AllowAnonymous]
        public ActionResult Details(int id)
        {
            Game item = _gameService.GetGameById(id);
            if (item == null)
            {
                return NotFound();
            }

            GameDetailsVM game = new GameDetailsVM()
            {
                Id = item.Id,
                Title = item.Title,
                Genre = item.Genre.Name,
                Developer = item.Developer.Name,
                Platforms = string.Join(", ",
                        item.GamePlatforms
                            .Select(gp => gp.Platform.Name)),
                Picture = item.Picture,
                ReleaseYear = item.ReleaseYear,
                Pegi = item.Pegi,
                Rating = item.Rating
            };

            return View(game);
        }

        // GET: GameController/Create
        public ActionResult Create()
        {
            var game = new GameCreateVM();
            game.Genres = _genreService.GetGenres()
                .Select(x => new GenrePairVM()
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToList();
            game.Platforms = _platformService.GetPlatforms()
               .Select(x => new PlatformPairVM()
               {
                   Id = x.Id,
                   Name = x.Name
               }).ToList();
            return View(game);
        }

        // POST: GameController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([FromForm] GameCreateVM game)
        {
            if (ModelState.IsValid)
            {
                var createdId = _gameService.Create(game.Title, game.GenreId,
                game.DeveloperName, game.SelectedPlatformIds, game.Picture,
                game.ReleaseYear, game.Pegi, game.Rating);
                if (createdId)
                {
                    return RedirectToAction(nameof(Index));
                }
            }

            return View();
        }

        // GET: GameController/Edit/5
        public IActionResult Edit(int id)
        {
            Game game = _gameService.GetGameById(id);

            if (game == null)
            {
                return NotFound();
            }

            GameEditVM model = new GameEditVM
            {
                Id = game.Id,
                Title = game.Title,
                GenreId = game.GenreId,
                DeveloperName = game.Developer.Name,
                Picture = game.Picture,

                SelectedPlatformIds = game.GamePlatforms
                    .Select(gp => gp.PlatformId)
                    .ToList(),

                ReleaseYear = game.ReleaseYear,
                Pegi = game.Pegi,
                Rating = game.Rating
            };

            model.Genres = _genreService.GetGenres()
                .Select(g => new GenrePairVM
                {
                    Id = g.Id,
                    Name = g.Name
                })
                .ToList();

            model.Platforms = _platformService.GetPlatforms()
                .Select(p => new PlatformPairVM
                {
                    Id = p.Id,
                    Name = p.Name
                })
                .ToList();

            return View(model);
        }

        // POST: GameController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, GameEditVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.Genres = _genreService.GetGenres()
                    .Select(g => new GenrePairVM
                    {
                        Id = g.Id,
                        Name = g.Name
                    })
                    .ToList();

                model.Platforms = _platformService.GetPlatforms()
                    .Select(p => new PlatformPairVM
                    {
                        Id = p.Id,
                        Name = p.Name
                    })
                    .ToList();

                return View(model);
            }

            bool updated = _gameService.Update(
                model.Id,
                model.Title,
                model.GenreId,
                model.DeveloperName,
                model.SelectedPlatformIds,
                model.Picture,
                model.ReleaseYear,
                model.Pegi,
                model.Rating);

            if (!updated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: GameController/Delete/5
        public ActionResult Delete(int id)
        {
            Game item = _gameService.GetGameById(id);
            if (item == null)
            {
                return NotFound();
            }
            GameDeleteVM product = new GameDeleteVM()
            {
                Id = item.Id,
                Title = item.Title,
                Genre = item.Genre.Name,
                Developer = item.Developer.Name,
                Platforms = string.Join(", ",
                        item.GamePlatforms
                            .Select(gp => gp.Platform.Name)),
                Picture = item.Picture,
                ReleaseYear = item.ReleaseYear,
                Pegi = item.Pegi,
                Rating = item.Rating
            };
            return View(product);
        }

        // POST: GameController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            var deleted = _gameService.RemoveById(id);

            if (deleted)
            {
                return this.RedirectToAction("Success");
            }
            else
            {
                return View();
            }
        }
        public IActionResult Success()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult TopByGenre()
        {
            var model = _gameService
                .GetTop3GamesByGenre()
                .ToDictionary(
                    x => x.Key,
                    x => x.Value.Select(MapGame).ToList());

            return View(model);
        }

        private static GameIndexVM MapGame(Game g)
        {
            return new GameIndexVM
            {
                Id = g.Id,
                Title = g.Title,
                Genre = g.Genre.Name,
                Developer = g.Developer.Name,
                Platforms = string.Join(", ",
                    g.GamePlatforms.Select(gp => gp.Platform.Name)),
                Picture = g.Picture,
                ReleaseYear = g.ReleaseYear,
                Pegi = g.Pegi,
                Rating = g.Rating
            };
        }
    }
}
