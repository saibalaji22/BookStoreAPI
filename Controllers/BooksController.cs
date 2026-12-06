using System;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreAPI.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class BooksController
    {
        [HttpGet]
        public string GetAllBooks()
        {
            return "Reading all books";
        }
    }
}

