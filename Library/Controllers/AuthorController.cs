using Library.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        [HttpGet("9.Feladat")]
        public IActionResult GetCategories(string nev)
        {
            using (var context = new LibrarydbContext())
            {
                try
                {
                    return Ok(context.Authors.Where(x => x.AuthorName == nev).Include(y => y.Books).ToList());
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }
        [HttpGet("12.Feladat")]
        public IActionResult Count()
        {
            using (var context = new LibrarydbContext())
            {
                try
                {
                    return Ok("Szerzök száma: " + context.Authors.Count());
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }
    }
}
