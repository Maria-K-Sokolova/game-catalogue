using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCatalog.Infrastructure.Data.Domain
{
    public class GamePlatform
    {
        // Composite Key
        public int GameId { get; set; }

        public int PlatformId { get; set; }

        // Navigation Properties
        public Game Game { get; set; } = null!;

        public Platform Platform { get; set; } = null!;
    }
}
