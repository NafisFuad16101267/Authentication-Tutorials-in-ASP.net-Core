using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FirstCoreMVCWebApplication.Controllers
{
    public class HomeController : Controller
    {
        [Authorize]
        public string Index()
        {
            return "This is the index action for Home Controller.";
        }

        [Authorize]
        public string GetAllHomes(string name)
        {
            return $"Return all home with name: {name}";
        }
    }
}
