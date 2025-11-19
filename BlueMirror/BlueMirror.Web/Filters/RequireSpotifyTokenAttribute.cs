
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;

//for checking if token is present in the session when using oauth
    namespace Reflection.Web.Filters
    {
        public class RequireSpotifyTokenAttribute : ActionFilterAttribute
        {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var actionName = context.ActionDescriptor.RouteValues["action"];

            // Skip the token check for AuthorizeSpotify and SpotifyCallback actions
            if (actionName == "AuthorizeSpotify" || actionName == "SpotifyCallback")
            {
                base.OnActionExecuting(context);
                return;
            }

            var session = context.HttpContext.Session;
            var token = session.GetString("SpotifyAccessToken");

            if (string.IsNullOrEmpty(token))
            {
                context.Result = new RedirectToActionResult("AuthorizeSpotify", "Home", null);
            }

            base.OnActionExecuting(context);
        }

    }
}


