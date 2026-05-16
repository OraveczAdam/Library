using System.Collections.Generic;

namespace Library.Controllers
{
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public List<BookDto> Books { get; set; } = new List<BookDto>();
    }
}
