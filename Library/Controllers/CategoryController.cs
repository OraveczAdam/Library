using Library.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        [HttpGet("11.Feladat")]
        public IActionResult Get()
        {
            using(var context = new LibrarydbContext())
            {
                try
                {
                    var list = context.Categories
                        .Select(c => new CategoryDto
                        {
                            CategoryId = c.CategoryId,
                            CategoryName = c.CategoryName,
                            Books = c.Books.Select(b => new BookDto
                            {
                                BookId = b.BookId,
                                Title = b.Title,
                                PublishDate = b.PublishDate,
                                AuthorId = b.AuthorId,
                                AuthorName = b.Author != null ? b.Author.AuthorName : null,
                                CategoryId = b.CategoryId,
                                CategoryName = b.Category != null ? b.Category.CategoryName : null
                            }).ToList()
                        })
                        .ToList();

                    return Ok(list);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }
    }
}
