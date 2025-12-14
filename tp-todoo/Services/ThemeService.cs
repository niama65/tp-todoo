using Microsoft.AspNetCore.Http;

namespace tp_todoo.Services
{
    public class ThemeService
    {
        public string GetCurrentTheme(HttpContext context)
        {
            return context.Session.GetString("Theme") ?? "light";
        }

        public void SetTheme(HttpContext context, string theme)
        {
            context.Session.SetString("Theme", theme);
        }

        public string ToggleTheme(HttpContext context)
        {
            string current = GetCurrentTheme(context);
            string next = current == "light" ? "dark" : "light";
            SetTheme(context, next);
            return next;
        }

        public string GetThemeClass(string theme)
        {
            return theme == "dark" ? "bg-dark text-white" : "bg-light";
        }
    }
}
