using System;
using BookStoreAPI.Model;
using BookStoreAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreAPI.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class BooksController: ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Book>> GetAllBooks()
        {
            return Ok(BooksRepository.GetAllBooks());
        }
        [HttpGet("{id}")]
        public ActionResult<Book> GetBookById([FromRoute] int id)
        {
            if(BooksRepository.CheckIfBookExist(id))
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
            else
            {
                return NotFound();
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
        [HttpPut]
        public ActionResult<Book> UpdateBook([FromBody] Book book)
        {
            if(!BooksRepository.CheckIfBookExist(book.BookId))
            {
                return NotFound();
            }
            BooksRepository.UpdateBook(book);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public ActionResult<Book> DeleteBook([FromRoute]int id)
        {
            if(!BooksRepository.CheckIfBookExist(id))
            {
                return NotFound();
            }
            BooksRepository.DeleteBook(id);
            return NoContent();
        }
    }
}

