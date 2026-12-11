using GameCatalog.Models.Genre;
using GameCatalog.Models.Platform;
using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Models.Game
{
    public class GameIndexVM
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Genre { get; set; } = null!;

        public string Developer { get; set; } = null!;

        public string Platforms { get; set; } = null!;

        public string Picture { get; set; } = null!;

        public int ReleaseYear { get; set; }

        public int Pegi { get; set; }

        public decimal Rating { get; set; }
    }
}
