using System;

namespace Library.Controllers
{
    public class CreateBookRequest
    {
        public string UserID { get; set; } = null!;
        public string Title { get; set; } = null!;
        public DateTime PublishDate { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
    }
}
