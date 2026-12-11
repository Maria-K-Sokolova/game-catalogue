using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCatalog.Infrastructure.Data.Domain
{
    public class Platform
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        // Navigation Property
        public ICollection<GamePlatform> GamePlatforms { get; set; }
            = new List<GamePlatform>();
    }
}
