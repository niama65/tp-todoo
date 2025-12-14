namespace tp_todoo.Services
{
    public class ISessionManagerService
    {
        public void Add(string key, object obj, HttpContext context);
        public T Get<T>(string key, HttpContext context);
    }
}
