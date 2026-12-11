using GameCatalog.Models.Game;

namespace GameCatalog.Models.Home
{
    public class HomeIndexVM
    {
        public GameIndexVM FeaturedGame { get; set; } = null!;

        public List<GameIndexVM> TopRatedGames { get; set; }
            = new();

        public List<GameIndexVM> RecentPcGames { get; set; }
            = new();

        public List<GameIndexVM> KidsGames { get; set; }
            = new();

        public Dictionary<string, List<GameIndexVM>> TopGamesByGenre
            = new();
    }
}
