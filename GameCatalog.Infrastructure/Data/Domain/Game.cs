using Humanizer.Localisation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCatalog.Infrastructure.Data.Domain
{
    public class Game
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        [Required]
        [Range(1970,2026)]
        public int ReleaseYear { get; set; }
        
        [Required]
        [Range(3, 18)]
        public int Pegi { get; set; }

        [Required]
        [Range(typeof(decimal), "1", "10")]
        public decimal Rating { get; set; }

        public string Picture { get; set; } = null!;

        // Foreign Keys
        public int GenreId { get; set; }

        public int DeveloperId { get; set; }

        // Navigation Properties
        public Genre Genre { get; set; } = null!;

        public Developer Developer { get; set; } = null!;

        public ICollection<GamePlatform> GamePlatforms { get; set; }
            = new List<GamePlatform>();
    }
}
