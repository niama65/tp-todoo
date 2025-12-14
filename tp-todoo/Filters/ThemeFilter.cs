using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace tp_todoo.Filters
{
    public class ThemeFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            var theme = context.HttpContext.Session.GetString("Theme") ?? "light";

            if (context.Controller is Controller controller)
            {
                controller.ViewBag.Theme = theme;
            }

            context.HttpContext.Items["Theme"] = theme;
        }
    }
}
