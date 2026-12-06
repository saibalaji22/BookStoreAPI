using System;
using BookStoreAPI.Model;
using BookStoreAPI.Model.CustomFilters;
using BookStoreAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreAPI.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class BooksController: ControllerBase
    {
       [HttpGet]
public ActionResult<List<Book>> GetAllBooks([FromQuery] string? author)
{
    if (!string.IsNullOrWhiteSpace(author))
    {
        return Ok(BooksRepository.GetBookByAuthor(author));
    }

    return Ok(BooksRepository.GetAllBooks());
}
        [HttpGet("{id}")]
        [ValidationBookIdFilter]
        public ActionResult<Book> GetBookById([FromRoute] int id)
        {
             Book? matchedBook = BooksRepository.GetBookById(id);
                if(matchedBook == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(matchedBook);
                }
        }

       
        [HttpPost]
        public ActionResult<Book> CreateBook([FromBody] Book book)
        {
            if(BooksRepository.CheckIfBookExist(book.BookId))
            {
                return BadRequest();
            }
            BooksRepository.AddBook(book);
            return CreatedAtAction(nameof(GetBookById),new {Id = book.BookId},book);

        }
        [HttpPut("{id}")]
        [ValidationBookIdFilter]
        public ActionResult<Book> UpdateBook([FromBody] Book book,[FromRoute] int id)
        {
            if(id != book.BookId)
            {
                return BadRequest();
            }
            BooksRepository.UpdateBook(book);
            return NoContent();
        }
        [HttpDelete("{id}")]
        [ValidationBookIdFilter]
        public ActionResult<Book> DeleteBook([FromRoute]int id)
        {
            BooksRepository.DeleteBook(id);
            return NoContent();
        }
    }
}

