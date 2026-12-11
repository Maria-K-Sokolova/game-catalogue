using GameCatalog.Core;

namespace GameCatalog.Models.Game
{
    public class GameCatalogVM
    {
        public List<GameIndexVM> Games { get; set; }
            = new();

        public GameSorting? PrimarySort { get; set; }

        public GameSorting? SecondarySort { get; set; }

        public string? Filter { get; set; }
    }
}
