using System;
using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.Model.DataAnnotations
{
    public class FuturePublishedYearCheck: ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
           
            if(value == null)
            {
                return new ValidationResult("Published year cannot be empty");
            }
            int? year = value as int?;
            if(year > DateTime.Now.Year)
            {
                return new ValidationResult("Future year is not allowed");
            }
            return ValidationResult.Success;
        }
    }
}