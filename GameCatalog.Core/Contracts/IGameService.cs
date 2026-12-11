using GameCatalog.Infrastructure.Data.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCatalog.Core.Contracts
{
    public interface IGameService
    {
        List<Game> GetGames();

        Game GetGameById(int gameId);

        List<Game> GetSortedGames(
            params GameSorting[] sortingCriteria);

        List<Game> GetTopRatedGames();

        Dictionary<string, List<Game>> GetGamesForKidsGroupedByGenre();

        List<Game> GetRecentPcGames();

        Dictionary<string, List<Game>> GetTop3GamesByGenre();

        public bool Create(string title, int genreId, string developerName, List<int> selectedPlatformIds, string picture, int releaseYear, int pegi, decimal rating);
        public bool Update(int id,
          string title,
          int genreId,
          string developerName,
          List<int> selectedPlatformIds,
          string picture,
          int releaseYear,
          int pegi,
          decimal rating);

        public bool RemoveById(int gameId);
    }
}
