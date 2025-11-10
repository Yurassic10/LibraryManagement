//using Microsoft.AspNetCore.Mvc.Filters;
//using Microsoft.AspNetCore.Mvc;

//namespace LibraryManagement.Helpers
//{
//    public class AuthorizeAttribute : ActionFilterAttribute
//    {
//        public override void OnActionExecuting(ActionExecutingContext context)
//        {
//            var username = context.HttpContext.Session.GetString("Username");
//            if (string.IsNullOrEmpty(username))
//            {
//                context.Result = new RedirectToActionResult("Login", "Account", null);
//            }
//        }
//    }
//}
