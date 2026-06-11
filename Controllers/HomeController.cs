using FirstCoreMVCWebApplication.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FirstCoreMVCWebApplication.Controllers
{
    public class HomeController : Controller
    {
        public string Index()
        {
            return "This is the index action for Home Controller.";
        }

        [CustomAuthorizationFilterAttribute]
        public string GetAllHomes(string name)
        {
            return $"Return all home with name: {name}";
        }
    }
}
