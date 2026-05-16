using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Library.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly Microsoft.Extensions.Configuration.IConfiguration _config;

        public BooksController(Microsoft.Extensions.Configuration.IConfiguration config)
        {
            _config = config;
        }
        [HttpGet("10.Feladat")]
        public IActionResult Get()
        {
            using (var context = new LibrarydbContext())
            {
                try
                {
                    var list = context.Books
                        .Select(b => new BookDto
                        {
                            BookId = b.BookId,
                            Title = b.Title,
                            PublishDate = b.PublishDate,
                            AuthorId = b.AuthorId,
                            AuthorName = b.Author.AuthorName,
                            CategoryId = b.CategoryId,
                            CategoryName = b.Category.CategoryName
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

        //[HttpPost("add")]
        //public IActionResult Add([FromBody] CreateBookRequest request)
        //{
        //    try
        //    {
        //        var uid = _config["UID"];
        //        if (string.IsNullOrEmpty(uid) || request.UserID != uid)
        //            return Unauthorized(new { message = "Nincs jogosultsága új könyv felvételéhez!" });

        //        using var context = new LibrarydbContext();

        //        var book = new Models.Book
        //        {
        //            Title = request.Title,
        //            PublishDate = request.PublishDate,
        //            AuthorId = request.AuthorId,
        //            CategoryId = request.CategoryId
        //        };

        //        context.Books.Add(book);
        //        context.SaveChanges();

        //        return StatusCode(201, new { message = "Könyv hozzáadása sikeresen megtörtént." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}
    }
}
