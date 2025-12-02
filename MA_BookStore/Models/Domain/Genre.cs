using System.ComponentModel.DataAnnotations;

namespace MA_BookStore.Models.Domain
{
    public class Genre
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
    }
}
