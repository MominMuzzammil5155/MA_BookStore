using MA_BookStore.Models.Domain;

namespace MA_BookStore.Repositories.Abstract
{
    public interface IBookService
    {
        bool Add(Book model);
        bool Update(Book model);
        bool Delete(int model);
        Book FindById(int id);
        IEnumerable<Book> GetAll();
    }
}
