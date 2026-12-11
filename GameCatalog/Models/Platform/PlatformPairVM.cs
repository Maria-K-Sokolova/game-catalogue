using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Models.Platform
{
    public class PlatformPairVM
    {
        public int Id { get; set; }

        [Display(Name = "Platform")]
        public string Name { get; set; } = null!;
    }
}
