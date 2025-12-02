using MA_BookStore.Models.Domain;

namespace MA_BookStore.Repositories.Abstract
{
    public interface IPublisherService
    {
        bool Add(Publisher model);
        bool Update(Publisher model);
        bool Delete(int model);
        Publisher FindById(int id);
        IEnumerable<Publisher> GetAll();
    }
}
