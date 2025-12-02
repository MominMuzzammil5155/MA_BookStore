using MA_BookStore.Models.Domain;

namespace MA_BookStore.Repositories.Abstract
{
    public interface IAuthorService
    {
        bool Add(Author model);
        bool Update(Author model);
        bool Delete(int model);
        Author FindById(int id);
        IEnumerable<Author> GetAll();
    }
}
