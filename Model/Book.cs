using System;
using System.ComponentModel.DataAnnotations;
using BookStoreAPI.Model.DataAnnotations;

namespace BookStoreAPI.Model
{
    public class Book
    {
        [Required]
        public int BookId{get; set;}
        [Required]
        public string? Title{get; set;}
        [Required]
        public string? Author{get; set;}
        [Required]
        public string? Genre{get; set;}
        [Range(1,10000)]
        public decimal Price{get; set;}
        [Range(1000,2100)]
        [FuturePublishedYearCheck]
        public int PublishedYear{get; set;}
    }
}