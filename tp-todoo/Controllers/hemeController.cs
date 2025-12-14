using Microsoft.AspNetCore.Mvc;
using tp_todoo.Services;

namespace tp_todoo.Controllers
{
    public class ThemeController : Controller
    {
        private readonly ThemeService _themeService;

        public ThemeController(ThemeService themeService)
        {
            _themeService = themeService;
        }

        public IActionResult Toggle()
        {
            _themeService.ToggleTheme(HttpContext);
            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}
