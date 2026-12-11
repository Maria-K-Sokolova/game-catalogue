using GameCatalog.Models.Genre;
using GameCatalog.Models.Platform;
using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Models.Game
{
    public class GameEditVM
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Title")]
        public string Title { get; set; } = null!;

        [Required]
        [Display(Name = "Genre")]
        public int GenreId { get; set; }

        public List<GenrePairVM> Genres { get; set; }
            = new();

        [Required]
        [Display(Name = "Developer")]
        public string DeveloperName { get; set; } = null!;

        [Required]
        [Display(Name = "Platforms")]
        public List<int> SelectedPlatformIds { get; set; }
            = new();

        public List<PlatformPairVM> Platforms { get; set; }
            = new();

        [Display(Name = "Picture")]
        public string Picture { get; set; } = null!;

        [Required]
        [Range(1970, 2026,
    ErrorMessage = "Release Year must be between 1970 and 2026.")]
        [Display(Name = "Release Year")]
        public int ReleaseYear { get; set; }

        [Required]
        [Range(3, 18)]
        [Display(Name = "PEGI")]
        public int Pegi { get; set; }

        [Required]
        [Range(typeof(decimal), "1", "10")]
        [Display(Name = "Rating")]
        public decimal Rating { get; set; }
    }
}
