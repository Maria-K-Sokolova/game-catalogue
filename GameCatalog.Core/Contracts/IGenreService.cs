using GameCatalog.Infrastructure.Data.Domain;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCatalog.Core.Contracts
{
    public interface IGenreService
    {
        List<Genre> GetGenres();
        Genre GetGenreById(int genreId);
        List<Game> GetGamesByGenre(int genreId);
        Dictionary<string, List<Game>> GetTopGamesByGenre();
    }
}
