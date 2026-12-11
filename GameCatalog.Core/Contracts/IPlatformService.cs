using GameCatalog.Infrastructure.Data.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCatalog.Core.Contracts
{
    public interface IPlatformService
    {
        List<Platform> GetPlatforms();
        Platform GetPlatformById(int platformId);
        List<Game> GetGamesByPlatform(int platformId);
        List<Game> GetRecentPcGames();
    }
}
