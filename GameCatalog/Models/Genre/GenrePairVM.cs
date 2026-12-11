using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Models.Genre
{
    public class GenrePairVM
    {
        public int Id { get; set; }

        [Display(Name = "Genre")]
        public string Name { get; set; } = null!;
    }
}
