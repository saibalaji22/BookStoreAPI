using System;
using BookStoreAPI.Model;

namespace BookStoreAPI.Repository
{
    public class BooksRepository
    {
       static List<Book> bookList = new List<Book>()
       {
             new Book { BookId = 1, Title = "1984", Author = "George Orwell", Genre = "Dystopian", Price = 299, PublishedYear = 1949 },
             new Book { BookId = 2, Title = "Animal Farm", Author = "George Orwell", Genre = "Satire", Price = 199, PublishedYear = 1945 },
             new Book { BookId = 3, Title = "The Hobbit", Author = "J.R.R. Tolkien", Genre = "Fantasy", Price = 399, PublishedYear = 1937 },
             new Book { BookId = 4, Title = "Harry Potter and the Philosopher's Stone", Author = "J.K. Rowling", Genre = "Fantasy", Price = 450, PublishedYear = 1997 },
            new Book { BookId = 5, Title = "The Alchemist", Author = "Paulo Coelho", Genre = "Fiction", Price = 250, PublishedYear = 1988 },
            new Book { BookId = 6, Title = "Wings of Fire", Author = "A.P.J. Abdul Kalam", Genre = "Autobiography", Price = 220, PublishedYear = 1999 }
        };

        static List<Book> GetAllBooks()
        {
            return bookList;
        }
        
    }
}