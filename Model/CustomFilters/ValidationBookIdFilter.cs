using System;
using BookStoreAPI.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookStoreAPI.Model.CustomFilters
{
    public class ValidationBookIdFilter: ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            int? id = context.ActionArguments["id"] as int?;
            if (id.HasValue)
            {
                if(!BooksRepository.CheckIfBookExist(id.Value))
                {
                    context.ModelState.AddModelError("id","Book does not exist");
                    context.Result = new BadRequestObjectResult(context.ModelState);
                }
            }
        }
    }
}