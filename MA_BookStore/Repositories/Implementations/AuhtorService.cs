using MA_BookStore.Models.Domain;
using MA_BookStore.Repositories.Abstract;

namespace MA_BookStore.Repositories.Implementations
{
    public class AuhtorService : IAuthorService
    {
        private readonly DatabaseContext context;
        public AuhtorService(DatabaseContext context)
        {
            this.context = context;
        }
        public bool Add(Author model)
        {
            try
            {
                context.Author.Add(model);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(int model)
        {
            try
            {
                var data = this.FindById(model);
                if (data == null)
                {
                    return false;
                }
                context.Author.Remove(data);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Author FindById(int id)
        {
            return context.Author.Find(id);
        }

        public IEnumerable<Author> GetAll()
        {
            return context.Author.ToList();
        }

        public bool Update(Author model)
        {
            try
            {
                context.Author.Update(model);
                context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

