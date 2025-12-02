using MA_BookStore.Models.Domain;

namespace MA_BookStore.Repositories.Abstract
{
    public interface IGenreService
    {
        bool Add(Genre model);
        bool Update(Genre model);
        bool Delete(int model);
        Genre FindById(int id);
        IEnumerable<Genre> GetAll();
    }
}
